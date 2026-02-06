using MyTwitter.Domain;

namespace Application.Common.Interfaces;

public interface IStorageService
{
    Task<MediaAttachment> UploadMediaAsync(
        Stream fileStream,
        string fileName,
        string key,
        string contentType,
        CancellationToken cancellationToken = default
    );
    Task DeleteMediaAsync(MediaAttachment mediaAttachment, CancellationToken cancellationToken = default);
    Task<string> GetPresignedUrlAsync(MediaAttachment mediaAttachment, CancellationToken cancellationToken = default);
}