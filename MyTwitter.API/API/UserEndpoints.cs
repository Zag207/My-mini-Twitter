using Application;
using Application.Common.DTO;
using Application.Mappings;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MyTwitter.Dtos;

namespace MyTwitter.API;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder api)
    {
        var userGroup = api.MapGroup("users").DisableAntiforgery();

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
        }).RequireAuthorization();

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
        }).RequireAuthorization(policy => policy.RequireClaim("RequireAdminRole"));

        userGroup.MapPost("/createUser", async (
            [FromForm] CreateUserDtoApi userDto,
            IValidator<CreateUserDtoApi> userDtoValidator,
            UserService userService,
            CancellationToken ct = default) =>
        {
            await userDtoValidator.ValidateAndThrowAsync(userDto, ct);

            var user = new CreateUserDto
            {
                UserName = userDto.UserName,
                Email = userDto.Email,
                Bio = userDto.Bio,
                Password =  userDto.Password
            };

            if (userDto.AvatarFile != null) 
                user.AvatarInfo = userDto.AvatarFile.ToAvatarAttachmentInfo();
            
            await userService.CreateUser(user, ct);

            return Results.Ok();
        }).RequireAuthorization();

        userGroup.MapDelete("/deleteUser/{userName}", async (
            string userName,
            UserService userService,
            CancellationToken ct = default
        ) =>
        {
            var deleteStatus = await userService.DeleteByUserNameAsync(userName, ct);
            
            if (deleteStatus)
                return Results.Ok();
            return Results.NotFound();
        }).RequireAuthorization();

        userGroup.MapPut("/updateUser/{userName}", async (
            string userName,
            UpdateUserDtoApi userDto,
            IValidator<UpdateUserDtoApi> userDtoValidator,
            UserService userService,
            CancellationToken ct = default
            ) =>
        {
            await  userDtoValidator.ValidateAndThrowAsync(userDto, ct);

            var user = new UpdateUserDto
            {
                UserName = userDto.UserName,
                Bio = userDto.Bio,
                Email = userDto.Email
            };
            
            try
            {
                await userService.UpdateUser(userName, user, ct);

                return Results.Ok();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound($"User with username {userDto.UserName} not found");
            }
        }).RequireAuthorization();

        userGroup.MapPost("/updateUser/{userName}/avatar", async (
            string userName,
            IFormFile avatarFile,
            UserService userService,
            CancellationToken ct = default
            ) =>
        {
            var updatedUser = new UpdateUserDto();
            
            updatedUser.NewAvatar =  avatarFile.ToAvatarAttachmentInfo();
            
            try
            {
                await userService.UpdateUser(userName, updatedUser, ct);

                return Results.Ok();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound($"User with username {userName} not found");
            }
        }).RequireAuthorization();
    }
}