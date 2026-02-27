using MyTwitter.Domain;

namespace Application.Common.DTO;

public record MediaDTO(
    MediaAttachmentType MediaType,
    string S3Key,
    int DisplayOrder,
    string ContentType,
    string MediaUrl
    );