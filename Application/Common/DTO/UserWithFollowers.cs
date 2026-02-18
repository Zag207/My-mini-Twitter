namespace Application.Common.DTO;

public class UserWithFollowersDto
{
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public int FollowersCount { get; set; }
}