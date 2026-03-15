using Application.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyTwitter.Domain;
using Persistence;

namespace Application;

public class FollowService
{
    private ILogger<FollowService> _logger;
    private MyTwitterContext _twitterContext;
    
    public FollowService(ILogger<FollowService> logger, MyTwitterContext twitterContext)
    {
        _logger = logger;
        _twitterContext = twitterContext;
    }

    public async Task<Result<bool>> FollowUser(
        string username,
        string usernameToFollow,
        CancellationToken ct)
    {
        _logger.LogInformation("Start following {username} to {usernameTo}", username, usernameToFollow);
        
        var user1 = await _twitterContext.Users
            .Include(u => u.FollowUsers)
            .FirstOrDefaultAsync(x => x.UserName == username, ct);
        var user2 = await _twitterContext.Users
            .FirstOrDefaultAsync(x => x.UserName == usernameToFollow, ct);

        if (user1 == null || user2 == null)
        {
            _logger.LogWarning("User {username} or {usernameTo} not found", username, usernameToFollow);
            return Result<bool>.Failure("NotFound", "User not found");
        }

        if (user1.FollowUsers.FirstOrDefault(f => f.FolloweeId == user2.Id) != null)
        {
            _logger.LogWarning("User {username} already follow to {usernameTo}", username, usernameToFollow);
            return Result<bool>.Failure("Already following", "Already following");
        }

        var newFollow = new Follow
        {
            FollowerId = user1.Id,
            FolloweeId = user2.Id
        };
        
        await  _twitterContext.Follows.AddAsync(newFollow, ct);
        await _twitterContext.SaveChangesAsync(ct);
        
        _logger.LogInformation("Create following {username} to {usernameTo}", username, usernameToFollow);
        return Result<bool>.Success(true);
    }
    
    public async Task<Result<bool>> UnFollowUser(
        string username,
        string usernameToFollow,
        CancellationToken ct)
    {
        _logger.LogInformation("Start unfollowing {username} to {usernameTo}", username, usernameToFollow);
        
        var user1 = await _twitterContext.Users.FirstOrDefaultAsync(x => x.UserName == username, ct);
        var user2 = await _twitterContext.Users.FirstOrDefaultAsync(x => x.UserName == usernameToFollow, ct);

        if (user1 == null || user2 == null)
        {
            _logger.LogWarning("User {username} or {usernameTo} not found", username, usernameToFollow);
            return Result<bool>.Failure("NotFound", "User not found");
        }

        var isFollowDelete = await _twitterContext.Follows
            .Where(fl => fl.FollowerId == user1.Id && fl.FolloweeId == user2.Id)
            .ExecuteDeleteAsync(ct) > 0;
        
        if (!isFollowDelete)
        {
            _logger.LogWarning("User {username} do not following to {usernameTo}", username, usernameToFollow);
            return Result<bool>.Failure("NotFound", "Follow not found");
        }
        
        _logger.LogInformation("Success executed unfollowing {username} to {usernameTo}", username, usernameToFollow);
        return Result<bool>.Success(true);
    }
}