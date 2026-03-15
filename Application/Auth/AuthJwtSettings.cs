namespace Application.Auth;

public class AuthJwtSettings
{
    public required string Issuer { get; set; }
    public required string Audience { get; set; }
    public required int ExpiresInMinutes { get; set; }
    public required string SecretKey { get; set; }
}