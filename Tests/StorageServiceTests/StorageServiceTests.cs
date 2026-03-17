using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using AwesomeAssertions;
using Tests.Shared;
using Xunit;
using Assert = Xunit.Assert;
using TestContext = Xunit.TestContext;

namespace Tests.StorageServiceTests;

public class StorageServiceTests : IClassFixture<MinIoFixture>
{
    MinIoFixture _fixture;
    
    public StorageServiceTests(MinIoFixture fixture)
    {
        _fixture = fixture;
    }
    
    [Fact]
    public async Task UploadFile_Success()
    {
        var s3Client = _fixture.GetS3Client();
        var storage = _fixture.GetStorageService();

        var fileName = "аватар1.jpg";
        var contentType = "image/jpeg";
        using var fileStream = File.OpenRead("UserAvatars/аватар1.jpg");

        var mediaData = await storage.UploadMediaAsync(
            fileStream,
            fileName,
            "avatars",
            0,
            contentType,
            TestContext.Current.CancellationToken);

        var response = await s3Client.GetObjectAsync(
            _fixture.TestBucketName,
            mediaData.S3Key,
            TestContext.Current.CancellationToken
        );

        response.HttpStatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteFile_Success()
    {
        var s3Client = _fixture.GetS3Client();
        var storage = _fixture.GetStorageService();
        
        var fileName = "аватар1.jpg";
        var contentType = "image/jpeg";
        using var fileStream = File.OpenRead("UserAvatars/аватар1.jpg");
        
        string extension = string.IsNullOrEmpty(fileName) ? "" : Path.GetExtension(fileName);
        string key = string.IsNullOrEmpty("avatars") ?
            $"{Guid.NewGuid()}{extension}" :
            $"{"avatars".TrimEnd("/")}{Guid.NewGuid()}{extension}";

        var request = new PutObjectRequest
        {
            BucketName = _fixture.TestBucketName,
            Key = key,
            InputStream = fileStream,
            ContentType = contentType,
            AutoCloseStream = true,
            AutoResetStreamPosition =  true,
            UseChunkEncoding = false,
        };
        
        await s3Client.PutObjectAsync(request, TestContext.Current.CancellationToken);

        await storage.DeleteMediaAsync(key, TestContext.Current.CancellationToken);

        try
        {
            await s3Client.GetObjectMetadataAsync(
                _fixture.TestBucketName,
                key,
                TestContext.Current.CancellationToken);
        }
        catch (AmazonS3Exception e)
        {
            Assert.Equal(HttpStatusCode.NotFound, e.StatusCode);
        }
    }
    
    [Fact]
    public async Task GetPresignedUrl_Success()
    {
        var s3Client = _fixture.GetS3Client();
        var storage = _fixture.GetStorageService();

        var fileName = "аватар1.jpg";
        var contentType = "image/jpeg";
        using var fileStream = File.OpenRead("UserAvatars/аватар1.jpg");

        var mediaData = await storage.UploadMediaAsync(
            fileStream,
            fileName,
            "avatars",
            0,
            contentType,
            TestContext.Current.CancellationToken);
        
        var http = new HttpClient();
        var httpRes = await http.GetAsync(
            mediaData.MediaUrl.Replace("https://", "http://"),
            TestContext.Current.CancellationToken
        );
        
        httpRes.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}