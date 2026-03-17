using Application.Common;
using Application.Common.DTO;
using Application.Common.Interfaces;
using Application.Extensions;
using Application.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyTwitter.Domain;
using Persistence;

namespace Application;

public class UserService
{
    private readonly IStorageService _storage;
    private readonly MyTwitterContext _db;
    private readonly ILogger<UserService> _logger;
    private readonly IPasswordService  _passwordService;

    public UserService(
        IStorageService storage, 
        MyTwitterContext db,  
        ILogger<UserService> logger,
        IPasswordService  passwordService)
    {
        _storage = storage;
        _db = db;
        _logger = logger;
        _passwordService = passwordService;
    }

    public async Task<Result<UserWithFollowersDto>> GetByUserNameWithFollowersAsync(string userName, CancellationToken ct =  default)
    {
        _logger.LogInformation("Getting user {UserName}", userName);

        var user = await _db.Users
                .Include(u => u.Followers)
                .Include(u => u.AvatarImageAttachment)
                .FirstOrDefaultAsync(u => u.UserName == userName, ct);
        
        if(user == null)
        {
            _logger.LogWarning("User {UserName} not found", userName);
            return Result<UserWithFollowersDto>.Failure("Db.NotFound", $"User not found");
        }

        var key = user.AvatarImageAttachment?.S3Key;
        var followersCount = user.Followers.Count;
        
        var avatarUrl = await _storage.GetPresignedUrlAsync(
            key,
            ct);

        _logger.LogInformation("Got avatarUrl from S3, with {keyS3}", key);

        return Result<UserWithFollowersDto>.Success(user.ToUserWithFollowersDto(followersCount, avatarUrl));
    }

    public async Task<List<UserWithFollowersDto>> GetUsersWithFollowersAsync(CancellationToken ct = default)
    {
        var usersWithAvatarAndFollowersCount = await _db.Users
            .Select(u => new
            {
                User = u,
                AvatarKeyS3 = u.AvatarImageAttachment != null ? u.AvatarImageAttachment.S3Key : null,
                FollowersCount = u.Followers.Count
            })
            .ToListAsync(ct);
        
        var tasks = usersWithAvatarAndFollowersCount.Select(async u => new
        {
            UserId =  u.User.Id,
            AvatarUrl = await _storage.GetPresignedUrlAsync(u.AvatarKeyS3, ct),
        }).ToList();

        var urls = await Task.WhenAll(tasks);
        var urlsDict = urls.ToDictionary(
            u => u.UserId,
            u => u.AvatarUrl
            );

        return usersWithAvatarAndFollowersCount.Select(u => 
            u.User.ToUserWithFollowersDto(u.FollowersCount, urlsDict.GetValueOrDefault(u.User.Id))).ToList();
    }
    
    public async Task<bool> DeleteByUserNameAsync(string userName, CancellationToken ct = default)
    {
        var user = await _db.Users
            .Include(user => user.AvatarImageAttachment)
            .FirstOrDefaultAsync(u => u.UserName == userName, ct);
        
        var a = await _db.Users.Where(u => u.UserName == userName).ExecuteDeleteAsync(ct);
        await _storage.DeleteMediaAsync(user?.AvatarImageAttachment?.S3Key, ct);

        return a > 0;
    }

    public async Task<Result<User>> CreateUser(CreateUserDto createUserDto, CancellationToken ct = default)
    {
        var isUserNameUnique = !await _db.Users
            .Select(u => u.UserName)
            .AnyAsync(username => username == createUserDto.UserName, ct);
        
        if (!isUserNameUnique)
        {
            _logger.LogWarning("The username {username} of the created user is not unique", 
                createUserDto.UserName);

            return Result<User>.Failure("Validation.NotUnique", "The username is not unique");
        }

        var passwordHash = _passwordService.HashPassword(createUserDto.Password);
        var user = new User
        {
            UserName = createUserDto.UserName,
            Email = createUserDto.Email,
            PasswordHash = passwordHash,
            Bio = createUserDto.Bio
        };

        if (createUserDto.AvatarInfo != null)
        {
            MediaDTO mediaDto;

            try
            {
                mediaDto = await _storage.UploadMediaAsync(
                    createUserDto.AvatarInfo.AvatarStream,
                    createUserDto.AvatarInfo.FileName,
                    "avatars",
                    0,
                    createUserDto.AvatarInfo.ContentType,
                    ct
                );

                var avatarAttachment = mediaDto.ToAvatarAttachment();

                user.AvatarImageAttachment = avatarAttachment;
            }
            catch (Exception e)
            {
                _logger.LogError("Some error with uploading avatar {file}. Error mes: {eMes}", 
                    createUserDto.AvatarInfo.FileName,
                    e.Message);
            }
        }
        
        await _db.Users.AddAsync(user, ct);
        await _db.SaveChangesAsync(ct);

        return Result<User>.Success(user);
    }

    public async Task<Result<UserBaseDto>> UpdateUser(string userName, UpdateUserDto updateUserDto, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName, ct);

        if (user == null)
        {
            _logger.LogWarning("User with {username} not found", updateUserDto.UserName);
            
            return Result<UserBaseDto>.Failure("Db.NotFound", "User not found");
        }

        if (!string.IsNullOrEmpty(updateUserDto.UserName))
        {
            var isNewUserNameUnique = await _db.Users.AllAsync(u => u.UserName != updateUserDto.UserName, ct);
            
            if (!isNewUserNameUnique)
            {
                _logger.LogWarning("The username {username} is not unique", updateUserDto.UserName);
                
                return Result<UserBaseDto>.Failure("Validation.NotUnique", "The username is not unique");
            }
        }

        user.UserName = updateUserDto.UserName.GetValueIfEmpty(user.UserName)!;
        user.Email = updateUserDto.Email.GetValueIfEmpty(user.Email)!;
        user.Bio = updateUserDto.Bio.GetValueIfEmpty(user.Bio);

        if (updateUserDto.NewAvatar != null)
        {
            var mediaDto = await _storage.UploadMediaAsync(
                updateUserDto.NewAvatar.AvatarStream,
                updateUserDto.NewAvatar.FileName,
                "avatars",
                0,
                updateUserDto.NewAvatar.ContentType,
                ct
                );
            
            user.AvatarImageAttachment = mediaDto.ToAvatarAttachment();
        }
        
        await  _db.SaveChangesAsync(ct);
        
        _logger.LogInformation("User {username} has been updated", updateUserDto.UserName);
        
        return Result<UserBaseDto>.Success(user.ToUserBaseDto());
    }

    public async Task<Result<UserBaseDto>> GetByUsernameUserBaseDto(string userName, CancellationToken ct = default)
    {
        _logger.LogInformation("Getting user {username}",  userName);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName, ct);

        if (user == null)
        {
            _logger.LogWarning("User {username} not found", userName);
            return Result<UserBaseDto>.Failure("Get.NotFound", $"User {userName} not found");
        }
        
        _logger.LogInformation("User {username} has been found", userName);
        return Result<UserBaseDto>.Success(user.ToUserBaseDto());
    }

    public async Task<Result<User>> GetUserByUsernameAsync(
        string userName,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting user {username}",  userName);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName, ct);

        if (user == null)
        {
            _logger.LogWarning("User {username} not found", userName);
            return Result<User>.Failure("Get.NotFound", $"User {userName} not found");
        }
        
        _logger.LogInformation("User {username} has been found", userName);
        return Result<User>.Success(user);
    }
}