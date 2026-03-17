using Application;
using Microsoft.Extensions.Logging.Abstractions;
using MyTwitter.Domain;
using Persistence;

namespace Tests.FollowServiceTests;

public class FollowTestsExtenssions
{
    public static FollowService GetFollowService(MyTwitterContext context)
    {
        return new FollowService(
            NullLogger<FollowService>.Instance,
            context);
    }

    public static (User, User) GetDefaultUsers()
    {
        var user1 = new User
        {
            UserName = "goida",
            Email = "goida@dfg.dgoret",
            PasswordHash = "hfjdgeirtertb",
            Bio = "kdfjghdkjhg",
        };
        var user2 = new User
        {
            UserName = "aboba",
            Email = "aboba@dfg.dgoret",
            PasswordHash = "hfjdgeirtertb",
            Bio = "kdfjghdkjhg",
        };
        
        return (user1, user2);
    }
}