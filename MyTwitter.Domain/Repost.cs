namespace MyTwitter.Domain;

public class Repost
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid PostId { get; set; }
    public Guid RepostedPostId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // юзер, который сделал репост
    public User? User { get; set; }
    
    // пост с репостом
    public Post? Post { get; set; } 
    
    // репостнутый пост
    public Post? RepostedPost { get; set; }
    
}