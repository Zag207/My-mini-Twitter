namespace MyTwitter.Domain;

public class Post
{
    public Guid Id { get; set; }
    public string Text { get; set; } = "";
    public int LikeCount { get; set; }
    public int DislikeCount { get; set; }
    public int RepostCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public Guid AuthorId { get; set; }
    
    public User? Author { get; set; }
    
    // если не null, значит пост с репостом, иначе без репоста
    public Repost? RepostPost { get; set; }
    public IList<Comment> Comments { get; set; } = new List<Comment>();
    public IList<Like> Likes { get; set; } = new List<Like>();
    public IList<Dislike> Dislikes { get; set; } = new List<Dislike>();
    public IList<Repost> Reposts { get; set; } = new List<Repost>();
    public IList<PostMediaAttachment> Medias { get; set; } = new  List<PostMediaAttachment>();
}