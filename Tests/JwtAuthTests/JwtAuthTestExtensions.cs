using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application;
using Application.Auth;
using Application.Common.DTO;
using Application.Common.Interfaces;
using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;
using MyTwitter.Domain;
using Persistence;
using Assert = Xunit.Assert;

namespace Tests.JwtAuthTests;

public static class JwtAuthTestExtensions
{
    public static IOptions<AuthJwtSettings> GetDefaultSettings()
        => Options.Create(new AuthJwtSettings
        {
            Issuer = "my-twitter",
            Audience = "api",
            ExpiresInMinutes = 2,
            SecretKey = "goida1234sl/ghslnkjdljfbsdhmvjbdflhktdkljhdfjbkbjkjg.mgnhdkfjndkjjljhjk"
        });

    public static IStorageService GetMoqedStorageService()
    {
        var storageService = new Mock<IStorageService>();
        
        storageService.Setup(db => db.UploadMediaAsync(
                It.IsAny<System.IO.Stream>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync(new MediaDTO
            (
                MediaAttachmentType.Image,
                Guid.NewGuid().ToString(),
                0,
                "image/jpeg",
                "http://localhost:3900/mediaUrl"
            ));
        
        return storageService.Object;
    }

    public static (UserService, JwtAuthService) GetUserService(MyTwitterContext context)
    {
        var passwordService = new BCryptPasswordService();
        var storageService = GetMoqedStorageService();
        
        var userService = new UserService(
            storageService, 
            context, 
            new NullLogger<UserService>(), 
            passwordService);
        
        var jwtAuthService = new JwtAuthService(
            userService,
            new JwtService(GetDefaultSettings(),  NullLogger<JwtService>.Instance),
            NullLogger<JwtAuthService>.Instance,
            passwordService);
        
        return (userService, jwtAuthService);
    }

    public static TokenValidationParameters GetTokenValidationParameters()
    {
        var authSettings = GetDefaultSettings().Value;
        
        return new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authSettings.SecretKey)),
            ValidIssuer = authSettings.Issuer,
            ValidAudience = authSettings.Audience,
            ClockSkew = TimeSpan.FromMinutes(5)
        };
    }

    public static async Task ValidateJwtToken(
        string token, 
        Action<IDictionary<string, object>> claimsValidationAction)
    {
        var jwtHandler = new JwtSecurityTokenHandler();
        
        jwtHandler.InboundClaimTypeMap.Clear();

        try
        {
            var validationResult =
                await jwtHandler.ValidateTokenAsync(token, GetTokenValidationParameters());
            
            validationResult.Should().NotBeNull();
            validationResult.IsValid.Should().BeTrue();
            
            claimsValidationAction(validationResult.Claims);
        }
        catch (SecurityTokenException e)
        {
            Assert.Fail("Token validation failed: " + e.Message);
        }
    }
}