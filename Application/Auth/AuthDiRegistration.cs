using System.Text;
using Application.Common.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Application.Auth;

public static class AuthDiRegistration
{
    public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration configuration)
    {
        var authJwtSettings = configuration.GetSection(nameof(AuthJwtSettings)).Get<AuthJwtSettings>();
        var key = Encoding.UTF8.GetBytes(authJwtSettings.SecretKey);
        
        services.Configure<AuthJwtSettings>(configuration.GetSection(nameof(AuthJwtSettings)));
        
        services.AddScoped<IAuthService, JwtAuthService>();
        services.AddScoped<JwtService>();

        services.AddAuthentication(options =>
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                JsonWebTokenHandler.DefaultMapInboundClaims = false;
                
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = authJwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = authJwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(5),
                };
            });
        
        services.AddAuthorization(options =>
        {
            options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
            options.AddPolicy("ForAll", 
                policy => policy.RequireRole("Admin", "User"));
        });

        return services;
    }
}