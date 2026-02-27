using Amazon.S3;
using Amazon.S3.Model;
using Application.Common.DTO;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyTwitter.Domain;

namespace Infrastructure.GarageS3;

public class GarageStorageService : IStorageService
{
    private readonly IAmazonS3 _client;
    private readonly IOptions<GarageS3Settings> _settings;
    private readonly TimeSpan _presignedUrlDefaultLiveTimeDays;
    private readonly ILogger<GarageStorageService> _logger;

    public GarageStorageService(
        IAmazonS3 client,
        IOptions<GarageS3Settings> settings,
        ILogger<GarageStorageService> logger
    )
    {
        _client = client;
        _settings = settings;
        _logger = logger;
        _presignedUrlDefaultLiveTimeDays = TimeSpan.FromDays(_settings.Value.PresignedUrlDefaultLiveTimeDays);
    }
    
    public async Task<MediaDTO> UploadMediaAsync(
        Stream fileStream, 
        string? fileName,
        string? prefix,
        int displayOrder = 0,
        string contentType = "application/octet-stream",
        CancellationToken cancellationToken = default
        )
    {
        _logger.LogInformation(
            "Uploading file {fileName} to bucket {bucketName}", 
            fileName, 
            _settings.Value.BucketName
            );
        
        if (fileStream == Stream.Null)
        {
            _logger.LogWarning("File {fileName} is null or empty", fileName);
            throw new ArgumentNullException(nameof(fileStream));
        }
        
        string extension = string.IsNullOrEmpty(fileName) ? "" : Path.GetExtension(fileName);
        string key = string.IsNullOrEmpty(prefix) ?
            $"{Guid.NewGuid()}{extension}" :
            $"{prefix.TrimEnd("/")}{Guid.NewGuid()}{extension}";

        var request = new PutObjectRequest
        {
            BucketName = _settings.Value.BucketName,
            Key = key,
            InputStream = fileStream,
            ContentType = contentType,
            AutoCloseStream = true,
            AutoResetStreamPosition =  true,
            UseChunkEncoding = false,
        };

        try
        {
            var response = await _client.PutObjectAsync(request, cancellationToken);

            _logger.LogInformation("Success uploading file to S3. Key: {keyS3}, ETag: {etag}, StatusCode: {code}.",
                key,
                response.ETag,
                response.HttpStatusCode);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Uploading file {fileName} canceled.", fileName);
            throw;
        }
        catch (AmazonS3Exception ex)
        {
            _logger.LogError("Error uploading file to S3. Key: {keyS3}, ErrorCode: {errorCode}, StatusCode: {statusCode}.",
                key,
                ex.ErrorCode,
                ex.StatusCode);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError("Unknown error in uploading file to S3. Key: {keyS3}, ErrorMessage: {mes}.",
                key,
                ex.Message);
        }
        

        var mediaType = contentType switch
        {
            "images/gif" => MediaAttachmentType.Gif,
            var ct when ct.Split("/")[0] == "image" => MediaAttachmentType.Image,
            var ct when  ct.Split("/")[0] == "video" => MediaAttachmentType.Video,
            var ct when  ct.Split("/")[0] == "audio" => MediaAttachmentType.Audio,
            _ => MediaAttachmentType.Other
        };
        
        var url = await GetPresignedUrlAsync(key, cancellationToken);

        if (url == null)
            throw new AmazonS3Exception("Failed getting url for uploaded object");
        
        return new MediaDTO
        (
            mediaType,
            key,
            displayOrder,
            contentType,
            url
        );
    }

    public async Task DeleteMediaAsync(
        string? key, 
        CancellationToken cancellationToken = default
        )
    {
        _logger.LogInformation("Deleting file {key}", key);
        
        if (string.IsNullOrEmpty(key))
        {
            _logger.LogWarning("Key is null or empty");
            return;
        }

        var request = new DeleteObjectRequest
        {
            BucketName = _settings.Value.BucketName,
            Key = key
        };

        try
        {
            var response = await _client.DeleteObjectAsync(request, cancellationToken);
            
            _logger.LogInformation("Success deleting file {key}. Status code: {statusCode}", 
                key, 
                response.HttpStatusCode
                );
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Deleting file with {key} canceled.", key);
            throw;
        }
        catch (Exception e)
        {
            _logger.LogError("Error deleting file {keyS3} with error {errorMessage}. Stack trace: {exStackTrace}", 
                key, 
                e.Message,
                e.StackTrace);
            throw;
        }
    }

    public async Task<string?> GetPresignedUrlAsync(
        string? key, 
        CancellationToken cancellationToken = default,
        TimeSpan expiresIn = default
        )
    {
        if (expiresIn == default)
            expiresIn = _presignedUrlDefaultLiveTimeDays;
        
        _logger.LogInformation("Getting presigned URL for {key}", key);
        
        if (string.IsNullOrEmpty(key))
        {
            _logger.LogWarning("Key is null or empty");
            return null;
        }
        
        expiresIn = expiresIn == default ? TimeSpan.FromDays(7) : expiresIn;

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _settings.Value.BucketName,
            Key = key,
            Expires = DateTime.UtcNow + expiresIn,
            Verb = HttpVerb.GET
        };

        try
        {
            var response = await _client.GetPreSignedURLAsync(request);

            _logger.LogInformation("Success getting presigned url for {key}.", key);
            return response;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Getting presigned URL for {key} canceled.", key);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError("Error in getting url. Key: {keyS3}. ExceptionMessage: {mes}. StackTrace: {exStackTrace}",
                key,
                ex.Message,
                ex.StackTrace);
            throw;
        }
    }
}