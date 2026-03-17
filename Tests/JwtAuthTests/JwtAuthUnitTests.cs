using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Common.DTO;
using AwesomeAssertions;
using Tests.Shared;
using Xunit;
using TestContext = Xunit.TestContext;

namespace Tests.JwtAuthTests;

public class JwtAuthUnitTests : IClassFixture<InMemoryDbFixture>
{
    private InMemoryDbFixture _inMemoryFixture;

    public JwtAuthUnitTests(InMemoryDbFixture inMemoryFixture)
    {
        _inMemoryFixture = inMemoryFixture;
    }
    
    [Fact]
    public async Task TestRegisterUser_Success()
    {
        await using var context = _inMemoryFixture.DbContext;

        var authSettings = JwtAuthTestExtensions.GetDefaultSettings().Value;
        var (_, jwtAuthService) = JwtAuthTestExtensions.GetUserService(context);

        var newUser = new CreateUserDto
        {
            UserName = "goida",
            Email = "goida@mail.ru",
            Password = "aboba",
            Bio = null,
            AvatarInfo = null
        };
        
        var result = await jwtAuthService.RegisterUser(newUser, TestContext.Current.CancellationToken);
        
        result.IsSuccess.Should().BeTrue();

        var token = result.Data!.JwtToken;

        var claimsValidationAction = (IDictionary<string, object> claims) =>
        {
            claims["username"].Should().Be(newUser.UserName);
            claims["email"].Should().Be(newUser.Email);
        };
        
        await JwtAuthTestExtensions.ValidateJwtToken(token, claimsValidationAction);
    }

    [Fact]
    public async Task TestLoginUser_Success()
    {
        await using var context = _inMemoryFixture.DbContext;
        
        var (userService, jwtAuthService) = JwtAuthTestExtensions.GetUserService(context);
        var newUser = new CreateUserDto
        {
            UserName = "goida",
            Email = "goida@mail.ru",
            Password = "aboba",
            Bio = null,
            AvatarInfo = null
        };
        
        await userService.CreateUser(newUser, TestContext.Current.CancellationToken);
        
        var resLogin = await jwtAuthService.Login(
            newUser.UserName, 
            newUser.Password,
            TestContext.Current.CancellationToken);
        
        resLogin.Should().NotBeNull();
        resLogin.IsSuccess.Should().BeTrue();
        resLogin.Data.Should().NotBeNull();
        
        var claimsValidationAction = (IDictionary<string, object> claims) =>
        {
            claims["username"].Should().Be(newUser.UserName);
            claims["email"].Should().Be(newUser.Email);
        };
        
        await JwtAuthTestExtensions.ValidateJwtToken(resLogin.Data, claimsValidationAction);
    }
    
    [Fact]
    public async Task TestLoginUser_IncorrectPassword_Failure()
    {
        await using var context = _inMemoryFixture.DbContext;
        
        var (userService, jwtAuthService) = JwtAuthTestExtensions.GetUserService(context);
        var newUser = new CreateUserDto
        {
            UserName = "goida",
            Email = "goida@mail.ru",
            Password = "aboba",
            Bio = null,
            AvatarInfo = null
        };
        
        await userService.CreateUser(newUser, TestContext.Current.CancellationToken);
        
        var resLogin = await jwtAuthService.Login(
            newUser.UserName, 
            "1234",
            TestContext.Current.CancellationToken);
        
        resLogin.Should().NotBeNull();
        resLogin.IsSuccess.Should().BeFalse();
        resLogin.Data.Should().BeNull();
    }
    
    [Fact]
    public async Task TestLoginUser_IncorrectUsername_Failure()
    {
        await using var context = _inMemoryFixture.DbContext;
        
        var (userService, jwtAuthService) = JwtAuthTestExtensions.GetUserService(context);
        var newUser = new CreateUserDto
        {
            UserName = "goida",
            Email = "goida@mail.ru",
            Password = "aboba",
            Bio = null,
            AvatarInfo = null
        };
        
        await userService.CreateUser(newUser, TestContext.Current.CancellationToken);
        
        var resLogin = await jwtAuthService.Login(
            "aboba", 
            newUser.Password,
            TestContext.Current.CancellationToken);
        
        resLogin.Should().NotBeNull();
        resLogin.IsSuccess.Should().BeFalse();
        resLogin.Data.Should().BeNull();
    }
}