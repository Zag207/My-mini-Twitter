using Application.Common.DTO;
using Application.Common.Interfaces;
using MyTwitter.Dtos;

namespace MyTwitter.API;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder api)
    {
        var authApi = api.MapGroup("/auth");

        authApi.MapPost("/register", async (
            CreateUserDto createUserDto,
            IAuthService authService,
            CancellationToken ct
            ) =>
        {
            var registerRes = await authService.RegisterUser(
                createUserDto,
                ct);
            
            if (registerRes.IsSuccess)
                return Results.Ok(registerRes.Data);
            return Results.BadRequest();
        });

        authApi.MapPost("/login", async (
            LoginDto loginDto,
            IAuthService authService,
            CancellationToken ct
            ) =>
        {
            var loginRes = await authService.Login(
                loginDto.Username,
                loginDto.Password,
                ct
            );
            
            if (loginRes.IsSuccess)
                return Results.Ok(new
                {
                    jwt = loginRes.Data
                });
            return Results.BadRequest();
        });
    }
}