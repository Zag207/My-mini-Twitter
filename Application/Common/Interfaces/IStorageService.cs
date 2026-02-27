using Application.Common.DTO;
using MyTwitter.Domain;

namespace Application.Common.Interfaces;

public interface IStorageService
{
    Task<MediaDTO> UploadMediaAsync(
        Stream fileStream,
        string? fileName,
        string? prefix,
        int displayOrder,
        string contentType,
        CancellationToken cancellationToken = default
    );
    Task DeleteMediaAsync(string? key, CancellationToken cancellationToken = default);

    Task<string?> GetPresignedUrlAsync(
        string? key,
        CancellationToken cancellationToken = default,
        TimeSpan expiresIn = default);
}