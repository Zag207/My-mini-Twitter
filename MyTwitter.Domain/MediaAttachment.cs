namespace MyTwitter.Domain;

public enum MediaAttachmentType
{
    Image,
    Video,
    Audio,
    Gif, 
    Document
}

public class MediaAttachment
{
    public Guid Id { get; set; }
    public MediaAttachmentType MediaType { get; set; }
    public string S3Key { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public string ContentType { get; set; } = null!;
    
    public Guid PostId { get; set; }
    
    public Post? Post { get; set; }
}