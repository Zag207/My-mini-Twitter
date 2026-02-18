namespace Application.Common.DTO;

public class UpdateUserDto
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public AvatarAttachmentInfo? NewAvatar { get; set; }
}