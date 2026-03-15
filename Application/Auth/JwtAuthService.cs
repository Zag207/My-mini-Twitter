using Application.Common;
using Application.Common.DTO;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Auth;

public class JwtAuthService : IAuthService
{
    UserService _userService;
    JwtService _jwtService;
    ILogger<JwtAuthService> _logger;
    IPasswordService _passwordService;

    public JwtAuthService(
        UserService userService, 
        JwtService jwtService, 
        ILogger<JwtAuthService> logger,
        IPasswordService passwordService)
    {
        _userService = userService;
        _jwtService = jwtService;
        _logger = logger;
        _passwordService = passwordService;
    }
    
    public async Task<Result<RegisterUserDto>> RegisterUser(CreateUserDto newUser,  CancellationToken ct = default)
    {
        _logger.LogInformation("Registering user {username}", newUser.UserName);
        
        var res = await _userService.CreateUser(newUser, ct);

        if (!res.IsSuccess)
        {
            _logger.LogWarning("Registering user {username} failed",  newUser.UserName);
            return Result<RegisterUserDto>.Failure(res.Error.Code, res.Error.Message);
        }
        
        var user = res.Data;
        _logger.LogInformation("Registered user {username}",  newUser.UserName);

        var resOut = new RegisterUserDto
        {
            User = user,
            JwtToken = _jwtService.GenerateToken(user!)
        };
        
        return Result<RegisterUserDto>.Success(resOut);
    }

    public async Task<Result<string>> Login(string username, string password, CancellationToken ct = default)
    {
        _logger.LogInformation($"Logining user {username}");

        var userResult = await _userService.GetUserByUsernameAsync(username, ct);

        if (!userResult.IsSuccess)
        {
            _logger.LogWarning("Logining user failed due to user {username} not found", username);
            return Result<string>.Failure("Logging.NotFound", $"User {username} not found");
        }
        
        var userPasswordHash = userResult.Data.PasswordHash;

        if (_passwordService.VerifyHashedPassword(userPasswordHash, password))
        {
            _logger.LogInformation("Logining success user {username}", username);
            return Result<string>.Success(_jwtService.GenerateToken(userResult.Data!));
        }

        _logger.LogWarning("User {username} password verifing is faild", username);
        return Result<string>.Failure("Login.Faild", "Password verifing is faild");
    }
}