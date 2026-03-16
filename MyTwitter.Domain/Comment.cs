namespace MyTwitter.Domain;

public class Comment
{
    public Guid Id { get; set; }
    public string Text { get; set; } = null!;
    public DateTime CreatedAt { get; set; } =  DateTime.UtcNow;
    public Guid AuthorId { get; set; }
    public Guid PostId { get; set; }
    
    public User? Author { get; set; }
    public Post? Post { get; set; }
}