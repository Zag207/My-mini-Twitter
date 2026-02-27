using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Application;
using Application.Common.Interfaces;
using Infrastructure;
using Infrastructure.GarageS3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Persistence;
using Testcontainers.Minio;
using Testcontainers.PostgreSql;
using Xunit;

namespace Tests.IntegrationTests;

public class PostgresAndMinIoFixture : IAsyncLifetime
{
    public string TestBucketName { get; } = "mytwitter-media-bucket";
    public PostgreSqlContainer Postgres { get; } = new PostgreSqlBuilder()
        .WithImage("postgres:15.15-alpine3.23")
        .WithDatabase("db")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();
    
    public MinioContainer Minio { get; } = new MinioBuilder()
        .WithImage("minio/minio:latest")  // или latest stable
        .WithUsername("testAccess")
        .WithPassword("testSecret")
        .Build();

    public string PostgresConnectionString => Postgres.GetConnectionString();
    public string MinioEndpoint => Minio.GetConnectionString();

    public MyTwitterContext? DbContext;
    // public Respawner? _respawner;

    public async Task<MyTwitterContext> GetDbContextAsync()
    {
        if (DbContext != null) return DbContext;

        var options = new DbContextOptionsBuilder<MyTwitterContext>()
            .UseNpgsql(PostgresConnectionString)
            .Options;
        
        DbContext = new MyTwitterContext(options);

        await DbContext.Database.MigrateAsync();
        return DbContext;
    }

    public AmazonS3Client GetS3Client()
    {
        string endpoint = MinioEndpoint;
        string accessKey = "testAccess";
        string secretKey = "testSecret";  

        var s3Config = new AmazonS3Config
        {
            ServiceURL = endpoint,
            ForcePathStyle = true,
            AuthenticationRegion = "us-east-1"
        };

        return new AmazonS3Client(
            new BasicAWSCredentials(accessKey, secretKey),
            s3Config
        );
    }

    public IStorageService GetStorageService()
    {
        var loggerStorageService = new NullLogger<GarageStorageService>();
        var storageOptions = Options.Create(new GarageS3Settings
        {
            BucketName = TestBucketName,
            Credentials = null,
            ForcePathStyle = true,
            Region = "test-region",
            ServiceURL = "test-service-url",
        });
        
        return new GarageStorageService(GetS3Client(), storageOptions, loggerStorageService);
    }
    
    public async Task<UserService> GetUserService()
    {
        var db = await GetDbContextAsync();
        var loggerUserService = new NullLogger<UserService>();
        var loggerStorageService = new NullLogger<GarageStorageService>();
        var passwordService = new TestPasswordService();
        var storageOptions = Options.Create(new GarageS3Settings
        {
            BucketName = TestBucketName,
            Credentials = null,
            ForcePathStyle = true,
            Region = "test-region",
            ServiceURL = "test-service-url",
        });
        
        var storage = new GarageStorageService(GetS3Client(), storageOptions, loggerStorageService);
        
        return new UserService(storage, db, loggerUserService, passwordService);
    }
    
    public async Task ResetStateAsync()
    {
        await DbContext.Database.EnsureDeletedAsync();
        await DbContext.Database.MigrateAsync();
    }
    
    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(Postgres.StartAsync(), Minio.StartAsync());
        await GetDbContextAsync();
        
        var s3Client = GetS3Client();

        // Создаём бакет (один раз при старте фикстуры)
        try
        {
            if (!await AmazonS3Util.DoesS3BucketExistV2Async(s3Client, TestBucketName))
            {
                await s3Client.PutBucketAsync(new PutBucketRequest
                {
                    BucketName = TestBucketName
                });
            }
        }
        catch (AmazonS3Exception ex) when (ex.ErrorCode == "BucketAlreadyOwnedByYou")
        {
            // Уже существует — нормально
        }
    }

    public async ValueTask DisposeAsync()
    {
        await Task.WhenAll(
            Postgres.StopAsync(), 
            Minio.StopAsync(), 
            DbContext?.DisposeAsync().AsTask() ?? Task.CompletedTask
            );
    }
}