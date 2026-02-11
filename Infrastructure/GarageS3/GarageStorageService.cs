using Amazon.S3;
using Amazon.S3.Model;
using Application.Common.DTO;
using Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using MyTwitter.Domain;

namespace Infrastructure.GarageS3;

public class GarageStorageService(IAmazonS3 client, IOptions<GarageS3Settings> settings) : IStorageService
{
    public async Task<MediaDTO> UploadMediaAsync(
        Stream fileStream, 
        string fileName,
        string? prefix,
        int displayOrder = 0,
        string contentType = "application/octet-stream",
        CancellationToken cancellationToken = default
        )
    {
        if (fileStream is null || fileStream == Stream.Null)
            throw new ArgumentNullException(nameof(fileStream));
        
        string extension = string.IsNullOrEmpty(fileName) ? "" : Path.GetExtension(fileName);
        string key = string.IsNullOrEmpty(prefix) ?
            $"{Guid.NewGuid()}{extension}" :
            $"{prefix.TrimEnd("/")}{Guid.NewGuid()}{extension}";

        var request = new PutObjectRequest
        {
            BucketName = settings.Value.BucketName,
            Key = key,
            InputStream = fileStream,
            ContentType = contentType,
            AutoCloseStream = true,
            AutoResetStreamPosition =  true,
            UseChunkEncoding = false,
        };
        
        await client.PutObjectAsync(request,  cancellationToken);

        var mediaType = contentType switch
        {
            "images/gif" => MediaAttachmentType.Gif,
            var ct when ct.Split("/")[0] == "image" => MediaAttachmentType.Image,
            var ct when  ct.Split("/")[0] == "video" => MediaAttachmentType.Video,
            var ct when  ct.Split("/")[0] == "audio" => MediaAttachmentType.Audio,
            _ => MediaAttachmentType.Other
        };
        
        return new MediaDTO
        (
            mediaType,
            key,
            displayOrder,
            contentType
        );
    }

    public async Task DeleteMediaAsync(
        string key, 
        CancellationToken cancellationToken = default
        )
    {
        if (string.IsNullOrEmpty(key))
            throw new ArgumentNullException(nameof(key));

        var request = new DeleteObjectRequest
        {
            BucketName = settings.Value.BucketName,
            Key = key
        };

        await client.DeleteObjectAsync(request, cancellationToken);
    }

    public async Task<string> GetPresignedUrlAsync(
        string key, 
        TimeSpan expiresIn = default, 
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(key))
            throw new ArgumentNullException(nameof(key));
        
        expiresIn = expiresIn == default ? TimeSpan.FromDays(7) : expiresIn;

        var request = new GetPreSignedUrlRequest
        {
            BucketName = settings.Value.BucketName,
            Key = key,
            Expires = DateTime.UtcNow + expiresIn,
            Verb = HttpVerb.GET
        };
        
        return await client.GetPreSignedURLAsync(request);
    }
}