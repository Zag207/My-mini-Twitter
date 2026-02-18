using Application;
using Persistence.Migrations;

namespace MyTwitter.API;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder api)
    {
        var userGroup = api.MapGroup("users");

        userGroup.MapGet("/{username}", async (
            string userName,
            UserService userService,
            CancellationToken ct = default) =>
        {
            try
            {
                var user = await userService.GetByUserNameWithFollowersAsync(userName, ct);
                
                return user == null ? 
                    Results.NotFound($"User {userName} not found") : 
                    Results.Ok(user);
            }
            catch (Exception e)
            {
                return Results.InternalServerError("Какая-то ошибка на сервере");
            }
        });

        userGroup.MapGet("/", async (
            UserService userService, 
            CancellationToken ct = default
            ) =>
        {
            try
            {
                var users = await userService.GetUsersWithFollowersAsync(ct);
                
                return Results.Ok(users);
            }
            catch (Exception e)
            {
                return Results.InternalServerError("Какая-то ошибка на сервере");
            }
        });
        
        
    }
}