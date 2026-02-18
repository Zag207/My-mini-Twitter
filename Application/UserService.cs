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

    public async Task<UserWithFollowersDto?> GetByUserNameWithFollowersAsync(string userName, CancellationToken ct =  default)
    {
        _logger.LogInformation("Getting user {UserName}", userName);

        User? user;

        try
        {
            user = await _db.Users
                .Include(u => u.Followers)
                .Include(u => u.AvatarImageAttachment)
                .FirstOrDefaultAsync(u => u.UserName == userName, ct);
        }
        catch (Exception e)
        {
            _logger.LogError("Failed to get user {UserName}. Exception: {eMes}", userName, e.Message);
            throw;
        }
        
        if(user == null)
        {
            _logger.LogWarning("User {UserName} not found", userName);
            return null;
        }

        var key = user.AvatarImageAttachment?.S3Key;
        var followersCount = user.Followers.Count;
        var res = new UserWithFollowersDto
        {
            UserName = user.UserName,
            Email = user.Email,
            Bio =  user.Bio,
            AvatarUrl =  null,
            CreatedAt = user.CreatedAt,
            FollowersCount = followersCount,
        };

        try
        {
            var avatarUrl = await _storage.GetPresignedUrlAsync(
                key,
                TimeSpan.FromDays(7),
                ct);

            _logger.LogInformation("Got avatarUrl from S3, with {keyS3}", key);

            res.AvatarUrl = avatarUrl;
        }
        catch (Exception e)
        {
            _logger.LogWarning("Failed to get user avatar {UserName} by key {keyS3}. Exception: {eMes}", 
                userName, 
                key,
                e.Message);
        }
        
        return res;
    }

    public async Task<List<UserWithFollowersDto>> GetUsersWithFollowersAsync(CancellationToken ct = default)
    {
        var users = await _db.Users
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.Email,
                u.Bio,
                u.CreatedAt,
                AvatarKeyS3 = u.AvatarImageAttachment != null ? u.AvatarImageAttachment.S3Key : null,
                FollowersCount = u.Followers.Count
            })
            .ToListAsync(ct);
        
        var tasks = users.Select(async u => new
        {
            UserId =  u.Id,
            AvatarUrl = await _storage.GetPresignedUrlAsync(u.AvatarKeyS3, TimeSpan.FromDays(7), ct),
        }).ToList();

        var urls = await Task.WhenAll(tasks);
        var urlsDict = urls.ToDictionary(
            u => u.UserId,
            u => u.AvatarUrl
            );

        return users.Select(u => new UserWithFollowersDto
        {
            UserName = u.UserName,
            AvatarUrl = urlsDict.TryGetValue(u.Id, out var url) ? url : null,
            Bio = u.Bio,
            CreatedAt = u.CreatedAt,
            Email = u.Email,
            FollowersCount = u.FollowersCount
        }).ToList();
    }
    
    public async Task<bool> DeleteByUserNameAsync(string userName, CancellationToken ct = default)
    {
        var a = await _db.Users.Where(u => u.UserName == userName).ExecuteDeleteAsync(ct);

        return a > 0;
    }

    public async Task<User> CreateUser(CreateUserDto createUserDto, CancellationToken ct = default)
    {
        var isUserNameUnique = await _db.Users
            .Select(u => u.UserName)
            .AllAsync(username => username != createUserDto.UserName, ct);
        
        if (!isUserNameUnique)
        {
            _logger.LogWarning("The username {username} of the created user is not unique", 
                createUserDto.UserName);

            throw new ArgumentException("The username is not unique");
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

        try
        {
            await _db.Users.AddAsync(user, ct);
            await _db.SaveChangesAsync(ct);
        }
        catch (Exception e)
        {
            _logger.LogError("Error with create new user {@user}. Error {@error}.", user, e);
            throw;
        }

        return user;
    }

    public async Task<User?> UpdateUser(UpdateUserDto updateUserDto, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == updateUserDto.UserName, ct);

        if (user == null)
        {
            _logger.LogWarning("User with {username} not found", updateUserDto.UserName);
            throw new KeyNotFoundException("User not found");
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
        
        return user;
    }
}