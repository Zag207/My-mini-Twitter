using Application.Common.DTO;
using Microsoft.AspNetCore.Http;

namespace Application.Mappings;

public static class AvatarAttachmentInfoMappingExtension
{
    public static AvatarAttachmentInfo ToAvatarAttachmentInfo(this IFormFile avatarFile)
    {
        return new AvatarAttachmentInfo
        {
            ContentType = avatarFile.ContentType,
            FileName = avatarFile.FileName,
            AvatarStream = avatarFile.OpenReadStream()
        };
    }
}