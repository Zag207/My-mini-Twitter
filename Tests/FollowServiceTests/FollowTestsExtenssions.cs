using Application;
using Microsoft.Extensions.Logging.Abstractions;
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
}