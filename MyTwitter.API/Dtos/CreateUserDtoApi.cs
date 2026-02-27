using Microsoft.AspNetCore.Mvc;

namespace MyTwitter.Dtos;

public class CreateUserDtoApi
{
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? Bio { get; set; }
    
    public IFormFile? AvatarFile { get; set; }
}