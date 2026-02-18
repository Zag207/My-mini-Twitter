namespace Application.Common.DTO;

public class CreateUserDto
{
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? Bio { get; set; }
    public AvatarAttachmentInfo? AvatarInfo { get; set; }
}