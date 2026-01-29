namespace MyTwitter.Domain;

public enum MediaType
{
    Video,
    Image,
    Gif
}

public class MediaForPost
{
    public Guid Id { get; set; }
    public string MediaUrl { get; set; } = null!;
    public MediaType MediaType { get; set; }
    public Guid PostId { get; set; }
    
    public Post? Post { get; set; }
}