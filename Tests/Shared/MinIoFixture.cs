using System.Threading.Tasks;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Application.Common.Interfaces;
using Infrastructure;
using Infrastructure.GarageS3;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Testcontainers.Minio;
using Xunit;

namespace Tests.Shared;

public class MinIoFixture : IAsyncLifetime
{
    public string TestBucketName { get; } = "mytwitter-media-bucket";
    
    public MinioContainer Minio { get; } = new MinioBuilder()
        .WithImage("minio/minio:latest")  // или latest stable
        .WithUsername("testAccess")
        .WithPassword("testSecret")
        .Build();
    
    public string MinioEndpoint => Minio.GetConnectionString();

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
    
    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(Minio.StartAsync());
        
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
            Minio.StopAsync()
            );
    }
}