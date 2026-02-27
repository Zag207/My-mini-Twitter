using Application.Common.DTO;
using MyTwitter.Domain;

namespace Application.Mappings;

public static class AvatarMediaAttachmentMappingExtension
{
    public static AvatarMediaAttachment ToAvatarAttachment(this MediaDTO mediaDto)
    {
        return new AvatarMediaAttachment
        {
            ContentType = mediaDto.ContentType,
            DisplayOrder = mediaDto.DisplayOrder,
            MediaType = mediaDto.MediaType,
            S3Key = mediaDto.S3Key,
            PresignedUrl = new MediaUrl(mediaDto.MediaUrl)
        };
    }
}