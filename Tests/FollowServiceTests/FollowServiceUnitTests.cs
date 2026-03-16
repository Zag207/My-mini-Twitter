using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using MyTwitter.Domain;
using Tests.Shared;
using Xunit;
using TestContext = Xunit.TestContext;

namespace Tests.FollowServiceTests;

public class FollowServiceUnitTests : IClassFixture<InMemoryDbFixture>
{
    private readonly InMemoryDbFixture _inMemoryFixture;

    public FollowServiceUnitTests(InMemoryDbFixture inMemoryFixture)
    {
        _inMemoryFixture = inMemoryFixture;
    }

    [Fact]
    public async Task TestFollowUsers_Success()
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

        await using var context = _inMemoryFixture.Context;
        
        await context.Users.AddAsync(user1, TestContext.Current.CancellationToken);
        await context.Users.AddAsync(user2, TestContext.Current.CancellationToken);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        
        var followService = FollowTestsExtenssions.GetFollowService(context);
        var followingRes = await followService.FollowUser(
            user1.UserName, 
            user2.UserName, 
            TestContext.Current.CancellationToken);
        
        var following = await context.Follows.FirstOrDefaultAsync(fl => 
            fl.FollowerId == user1.Id && fl.FolloweeId == user2.Id, TestContext.Current.CancellationToken);
        var followingDoNotExist = await context.Follows.FirstOrDefaultAsync(fl => 
            fl.FollowerId == user2.Id && fl.FolloweeId == user1.Id, TestContext.Current.CancellationToken);
        
        followingRes.IsSuccess.Should().BeTrue();
        followingRes.Data.Should().BeTrue();

        following.Should().NotBeNull();
        followingDoNotExist.Should().BeNull();
    }
}