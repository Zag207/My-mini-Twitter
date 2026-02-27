namespace MyTwitter.Dtos;

public class UpdateUserDtoApi
{
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Bio { get; set; }
    
    public IFormFile? AvatarFile { get; set; }
}