using MyTwitter.Domain;

namespace Application.Common.DTO;

public class RegisterUserDto
{
    public User? User { get; set; } = null!;
    public string JwtToken { get; set; } = String.Empty;
}