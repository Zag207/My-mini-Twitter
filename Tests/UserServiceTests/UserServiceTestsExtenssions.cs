using System.Threading.Tasks;
using Amazon.S3;
using Application;
using Infrastructure;
using Infrastructure.GarageS3;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Persistence;

namespace Tests.UserServiceTests;

public class UserServiceTestsExtenssions
{
    public static async Task<UserService> GetUserService(
        MyTwitterContext db,
        string testBucketName,
        AmazonS3Client s3Client
        )
    {
        var loggerUserService = new NullLogger<UserService>();
        var loggerStorageService = new NullLogger<GarageStorageService>();
        var passwordService = new TestPasswordService();
        var storageOptions = Options.Create(new GarageS3Settings
        {
            BucketName = testBucketName,
            Credentials = null,
            ForcePathStyle = true,
            Region = "test-region",
            ServiceURL = "test-service-url",
        });
        
        var storage = new GarageStorageService(s3Client, storageOptions, loggerStorageService);
        
        return new UserService(storage, db, loggerUserService, passwordService);
    }
}