using Application.Common.DTO;
using MyTwitter.Domain;

namespace Application.Mappings;

public static class UserMappingExtension
{
    public static UserBaseDto ToUserBaseDto(this User user, string? avatarUrl = null)
    {
        return new UserBaseDto
        {
            UserName = user.UserName,
            Email = user.Email,
            Bio =  user.Bio,
            AvatarUrl = avatarUrl,
            CreatedAt = user.CreatedAt,
        };
    }

    public static UserWithFollowersDto ToUserWithFollowersDto(this User user, 
        int followersCount, 
        string? avatarUrl = null)
    {
        return new UserWithFollowersDto
        {
            UserName = user.UserName,
            Email = user.Email,
            Bio = user.Bio,
            AvatarUrl = avatarUrl,
            CreatedAt = user.CreatedAt,
            FollowersCount = followersCount
        };
    }
}