using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Common.DTO;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MyTwitter.Domain;

namespace Application.Auth;

public class JwtService(
    IOptions<AuthJwtSettings> settings,
    ILogger<JwtService> logger)
{
    public string GenerateToken(User user)
    {
        logger.LogInformation($"Generating token for user {user.UserName}");
        
        var tokenHandler = new JwtSecurityTokenHandler();
        
        var claims = new List<Claim>
        {
            new("username", user.UserName),
            new("email", user.Email),
            new("role", user.Role.ToString()),
        };

        var jwtToken = new JwtSecurityToken(
            expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(settings.Value.ExpiresInMinutes)),
            claims: claims,
            issuer: settings.Value.Issuer,
            audience: settings.Value.Audience,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Value.SecretKey)),
                SecurityAlgorithms.HmacSha256
            )
        );
        
        logger.LogInformation($"Success generated token for user {user.UserName}");
        
        return tokenHandler.WriteToken(jwtToken);
    }
}