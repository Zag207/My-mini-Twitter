namespace MyTwitter.Domain;

public class User
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string? Bio { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsVerified { get; set; }
    public Role Role { get; set; } =  Role.User;
    
    public IList<Post> Posts { get; set; } = new List<Post>();
    public IList<Comment> Comments { get; set; } = new List<Comment>();
    public IList<Like> Likes { get; set; } = new List<Like>();
    public IList<Dislike> Dislikes { get; set; } = new List<Dislike>();
    public IList<Repost> Reposts { get; set; } = new List<Repost>();
    public AvatarMediaAttachment? AvatarImageAttachment { get; set; }
    
    public IList<Follow> Followers { get; set; } = new List<Follow>();
    public IList<Follow> FollowUsers { get; set; } = new List<Follow>();
}
