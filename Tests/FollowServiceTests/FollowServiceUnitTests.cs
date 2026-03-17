using System.Threading.Tasks;
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using MyTwitter.Domain;
using Tests.Shared;
using Xunit;
using TestContext = Xunit.TestContext;

namespace Tests.FollowServiceTests;

public class FollowServiceUnitTests : IClassFixture<PostgresFixture>
{
    private readonly PostgresFixture _postgresFixture;

    public FollowServiceUnitTests(PostgresFixture postgresFixture)
    {
        _postgresFixture = postgresFixture;
    }
    
    [Fact]
    public async Task TestFollowUsers_Success()
    {
        var (user1, user2) = FollowTestsExtenssions.GetDefaultUsers();

        await _postgresFixture.ResetStateAsync();
        var context = _postgresFixture.DbContext;
        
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
    
    [Fact]
    public async Task TestUnfollowUsers_Success()
    {
        var (user1, user2) = FollowTestsExtenssions.GetDefaultUsers();
        var newFollow = new Follow
        {
            Follower = user1,
            Followee = user2
        };

        await _postgresFixture.ResetStateAsync();
        var context = _postgresFixture.DbContext;
        
        await context.Users.AddAsync(user1, TestContext.Current.CancellationToken);
        await context.Users.AddAsync(user2, TestContext.Current.CancellationToken);
        await context.Follows.AddAsync(newFollow, TestContext.Current.CancellationToken);
        
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        
        var followService = FollowTestsExtenssions.GetFollowService(context);
        
        var unfollowingRes = await followService.UnFollowUser(
            user1.UserName, 
            user2.UserName, 
            TestContext.Current.CancellationToken);
        
        var following = await context.Follows.FirstOrDefaultAsync(fl => 
            fl.FollowerId == user1.Id && fl.FolloweeId == user2.Id, TestContext.Current.CancellationToken);
        
        unfollowingRes.IsSuccess.Should().BeTrue();
        unfollowingRes.Data.Should().BeTrue();

        following.Should().BeNull();
    }

    [Fact]
    public async Task TestFollowUsers_Failure()
    {
        var (user1, user2) = FollowTestsExtenssions.GetDefaultUsers();
        
        await _postgresFixture.ResetStateAsync();
        var context = _postgresFixture.DbContext;
        
        await context.Users.AddRangeAsync([user1, user2],  TestContext.Current.CancellationToken);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        
        var followService = FollowTestsExtenssions.GetFollowService(context);
        var followRes = await followService.FollowUser(
            user1.UserName, 
            "dfkjghd",
            TestContext.Current.CancellationToken);
        var following = await context.Follows.FirstOrDefaultAsync(
            fl => fl.FollowerId == user1.Id && fl.FolloweeId == user2.Id, 
            TestContext.Current.CancellationToken);
        
        followRes.IsSuccess.Should().BeFalse();
        following.Should().BeNull();
    }
    
    [Fact]
    public async Task TestUnFollowUsers_Failure()
    {
        var (user1, user2) = FollowTestsExtenssions.GetDefaultUsers();
        var newFollow = new Follow
        {
            Follower = user1,
            Followee = user2
        };
        
        await _postgresFixture.ResetStateAsync();
        var context = _postgresFixture.DbContext;
        
        await context.Users.AddRangeAsync([user1, user2],  TestContext.Current.CancellationToken);
        await context.Follows.AddAsync(newFollow, TestContext.Current.CancellationToken);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        
        var followService = FollowTestsExtenssions.GetFollowService(context);
        var followRes = await followService.UnFollowUser(
            user1.UserName, 
            "dfkjghd",
            TestContext.Current.CancellationToken);
        var following = await context.Follows.FirstOrDefaultAsync(
            fl => fl.FollowerId == user1.Id && fl.FolloweeId == user2.Id, 
            TestContext.Current.CancellationToken);
        
        followRes.IsSuccess.Should().BeFalse();
        following.Should().NotBeNull();
    }
}