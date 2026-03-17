using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Application.Common.DTO;
using Application.Mappings;
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using MyTwitter.Domain;
using Tests.Shared;
using Xunit;
using MinIoFixture = Tests.Shared.MinIoFixture;
using TestContext = Xunit.TestContext;

namespace Tests.UserServiceTests;

public class UserServiceTests : IClassFixture<MinIoFixture>, IClassFixture<PostgresFixture>
{
    record FileUploadData(string Path, string ContentType, string FileName);
    
    MinIoFixture _minIofixture;
    PostgresFixture _postgresFixture;

    public UserServiceTests(MinIoFixture minIofixture, PostgresFixture postgresFixture)
    {
        _minIofixture = minIofixture;
        _postgresFixture =  postgresFixture; 
    }

    [Fact]
    public async Task CreateUser_ValidData_Success()
    {
        await _postgresFixture.ResetStateAsync();
        
        var db = _postgresFixture.DbContext;
        var storage = _minIofixture.GetStorageService();
        var userService = await UserServiceTestsExtenssions.GetUserService(
            db,
            _minIofixture.TestBucketName,
            _minIofixture.GetS3Client()
            );
        
        var avatarStream = File.OpenRead("./UserAvatars/аватар1.jpg");
        
        var newUser = new CreateUserDto
        {
            UserName = "test-user",
            Password = "test-password",
            Email = "test-email",
            Bio = "test-bio",
            AvatarInfo = new AvatarAttachmentInfo
            {
                AvatarStream = avatarStream,
                ContentType = "image/jpeg",
                FileName = "аватар1.jpg"
            }
        }; 
        var resultCreate = await userService.CreateUser(
            newUser, 
            TestContext.Current.CancellationToken
            );
        var user = await db.Users
            .Include(u => u.AvatarImageAttachment)
            .FirstOrDefaultAsync(
                u => u.UserName == newUser.UserName, 
                TestContext.Current.CancellationToken
            );
        
        avatarStream.Close();

        var avatarUrl = await storage.GetPresignedUrlAsync(
            user.AvatarImageAttachment?.S3Key, 
            TestContext.Current.CancellationToken); 
        
        
        user.Should().NotBeNull();
        resultCreate.IsSuccess.Should().BeTrue();
        resultCreate.Data.Should().NotBeNull();
        user.UserName.Should().Be(resultCreate.Data.UserName);
        
        avatarUrl.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateUser_UsernameNotUnique_Failrue()
    {
        await _postgresFixture.ResetStateAsync();
        
        var db = _postgresFixture.DbContext;
        var userService = await UserServiceTestsExtenssions.GetUserService(
            db,
            _minIofixture.TestBucketName,
            _minIofixture.GetS3Client()
        );
        
        var user = new User
        {
            UserName = "TestUser",
            Email = "TestEmail@gmail.com",
            PasswordHash = "dsfhldhdh",
            Bio = "Что-то",
        };
        
        var userNew = new CreateUserDto
        {
            UserName = "TestUser",
            Password = "test-password",
            Email = "test-email",
            Bio = "test-bio",
        };
        
        await db.Users.AddAsync(user, TestContext.Current.CancellationToken);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        
        var result = await userService.CreateUser(userNew, TestContext.Current.CancellationToken);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("Validation.NotUnique");
    }

    [Fact]
    public async Task GetUser_Success()
    {
        await _postgresFixture.ResetStateAsync();
        
        var db = _postgresFixture.DbContext;
        var storage = _minIofixture.GetStorageService();
        var userService = await UserServiceTestsExtenssions.GetUserService(
            db,
            _minIofixture.TestBucketName,
            _minIofixture.GetS3Client()
        );

        var avatarStream = File.OpenRead("./UserAvatars/аватар1.jpg");
        var mediaResult = await storage.UploadMediaAsync(
            avatarStream,
            "аватар1.jpg",
            "avatars",
            0,
            "image/jpg",
            TestContext.Current.CancellationToken);
        
        avatarStream.Close();
        
        var avatarUrl = await storage.GetPresignedUrlAsync(
            mediaResult.S3Key,
            TestContext.Current.CancellationToken
        );
        
        var user = new User
        {
            UserName = "TestUser",
            Email = "TestEmail@gmail.com",
            PasswordHash = "dsfhldhdh",
            Bio = "Что-то",
            AvatarImageAttachment = mediaResult.ToAvatarAttachment()
        };
        
        await db.Users.AddAsync(user, TestContext.Current.CancellationToken);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await userService.GetByUserNameWithFollowersAsync(
            user.UserName,
            TestContext.Current.CancellationToken);
        
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.UserName.Should().Be(user.UserName);

        result.Data.AvatarUrl.Should().NotBeNull();
    }
    
    [Fact]
    public async Task GetUsers_Success()
    {
        await _postgresFixture.ResetStateAsync();
        
        var db = _postgresFixture.DbContext;
        var storage = _minIofixture.GetStorageService();
        var userService = await UserServiceTestsExtenssions.GetUserService(
            db,
            _minIofixture.TestBucketName,
            _minIofixture.GetS3Client()
        );

        var fileUploadData = new List<FileUploadData>{
            new
            (
                Path: "UserAvatars/аватар1.jpg",
                ContentType: "image/jpeg",
                FileName: "аватар1.jpg"
            ),
            new
            (
                Path: "UserAvatars/аватар2.jpeg",
                ContentType: "image/jpeg",
                FileName: "аватар2.jpeg"
            ),
            new
            (
                Path: "UserAvatars/аватар3.jpeg",
                ContentType: "image/jpeg",
                FileName: "аватар3.jpeg"
            )
        };

        var tasks = fileUploadData.Select(async fp => await storage.UploadMediaAsync(
            File.OpenRead(fp.Path),
            fp.FileName,
            "avatars",
            0,
            fp.ContentType,
            TestContext.Current.CancellationToken
        )).ToList();
        var medias = await Task.WhenAll(tasks);
        var urls = new Dictionary<string, string>
        {
            {"TestUser1", medias[0].MediaUrl},
            {"TestUser2", medias[1].MediaUrl},
            {"TestUser3", medias[2].MediaUrl}
        };
            
        List<User> users =
        [
            new User
            {
                UserName = "TestUser1",
                Email = "TestEmail@gmail.com",
                PasswordHash = "dsfhldhdh",
                Bio = "Что-то",
                AvatarImageAttachment = medias[0].ToAvatarAttachment()
            }, 
            new User
            {
                UserName = "TestUser2",
                Email = "TestEmail@gmail.com",
                PasswordHash = "dsfhldhdh",
                Bio = "Что-то",
                AvatarImageAttachment = medias[1].ToAvatarAttachment()
            }, 
            new User
            {
                UserName = "TestUser3",
                Email = "TestEmail@gmail.com",
                PasswordHash = "dsfhldhdh",
                Bio = "Что-то",
                AvatarImageAttachment = medias[2].ToAvatarAttachment()
            }
        ];
        
        await db.AddRangeAsync(users, TestContext.Current.CancellationToken);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        
        var result = await userService.GetUsersWithFollowersAsync(
            TestContext.Current.CancellationToken);
        
        result.Select(u => u.UserName)
            .Should().BeEquivalentTo(users.Select(u => u.UserName));

        result.Select(u => u.AvatarUrl.Should().BeEquivalentTo(urls[u.UserName]));
    }

    [Fact]
    public async Task DeleteUser_Success()
    {
        await _postgresFixture.ResetStateAsync();
        
        var db = _postgresFixture.DbContext;
        var storage = _minIofixture.GetStorageService();
        var userService = await UserServiceTestsExtenssions.GetUserService(
            db,
            _minIofixture.TestBucketName,
            _minIofixture.GetS3Client()
        );

        var fp = new FileUploadData(
            Path: "UserAvatars/аватар1.jpg",
            ContentType: "image/jpeg",
            FileName: "аватар1.jpg");
        
        var media = await storage.UploadMediaAsync(
            File.OpenRead(fp.Path),
            fp.FileName,
            "avatars",
            0,
            fp.ContentType,
            TestContext.Current.CancellationToken);
        
        var user = new User
        {
            UserName = "TestUser1",
            Email = "TestEmail@gmail.com",
            PasswordHash = "dsfhldhdh",
            Bio = "Что-то",
            AvatarImageAttachment = media.ToAvatarAttachment()
        };

        await db.AddAsync(user, TestContext.Current.CancellationToken);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var mediaId = user.AvatarImageAttachment.Id;
        
        var deleteResult = await userService.DeleteByUserNameAsync(
            user.UserName,  
            TestContext.Current.CancellationToken);
        var mediaDeleteStatus = await db.MediaAttachments.FirstOrDefaultAsync(
            m => m.Id == mediaId,
            TestContext.Current.CancellationToken
            );
        
        using var http = new HttpClient();
        var response = await http.SendAsync(new HttpRequestMessage(
            HttpMethod.Get,
            media.MediaUrl.Replace("https://", "http://")
        ), TestContext.Current.CancellationToken);
        
        var deleteStatus = await db.Users.FirstOrDefaultAsync(
            u => u.UserName == user.UserName,  
            TestContext.Current.CancellationToken);

        deleteResult.Should().BeTrue();
        mediaDeleteStatus.Should().BeNull();
        deleteStatus.Should().BeNull();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task UpdateUser_Success()
    {
        await _postgresFixture.ResetStateAsync();
        
        var db = _postgresFixture.DbContext;
        var storage = _minIofixture.GetStorageService();
        var userService = await UserServiceTestsExtenssions.GetUserService(
            db,
            _minIofixture.TestBucketName,
            _minIofixture.GetS3Client()
        );
        
        var fp = new FileUploadData(
            Path: "UserAvatars/аватар1.jpg",
            ContentType: "image/jpeg",
            FileName: "аватар1.jpg");
        
        var media = await storage.UploadMediaAsync(
            File.OpenRead(fp.Path),
            fp.FileName,
            "avatars",
            0,
            fp.ContentType,
            TestContext.Current.CancellationToken);
        
        var user = new User
        {
            UserName = "TestUser1",
            Email = "TestEmail@gmail.com",
            PasswordHash = "dsfhldhdh",
            Bio = "Что-то",
            AvatarImageAttachment = media.ToAvatarAttachment()
        };

        await db.AddAsync(user, TestContext.Current.CancellationToken);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var updateUser = new UpdateUserDto
        {
            Email = "goida@gmail.com",
        };
        
        var updateResult = await userService.UpdateUser(
            user.UserName,
            updateUser,
            TestContext.Current.CancellationToken);
        
        var updatedUser = await db.Users.FirstOrDefaultAsync(
            u => u.UserName == user.UserName,
            TestContext.Current.CancellationToken);
        
        updateResult.IsSuccess.Should().BeTrue();
        updatedUser!.Email.Should().Be(updateUser.Email);
        updateResult.Data!.Bio.Should().Be(user.Bio);
    }
}