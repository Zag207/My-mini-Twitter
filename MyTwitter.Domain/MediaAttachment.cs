namespace MyTwitter.Domain;

public enum MediaAttachmentType
{
    Image,
    Video,
    Audio,
    Gif, 
    Other
}

public enum MediaAttachmentDiscriminatorType
{
    UserAvatar,
    PostAttachment
}

public abstract class MediaAttachment
{
    public Guid Id { get; set; }
    public MediaAttachmentType MediaType { get; set; }
    public string S3Key { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public string ContentType { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

public class AvatarMediaAttachment :  MediaAttachment
{
    public Guid UserId { get; set; }
    public User? User { get; set; }
}

public class PostMediaAttachment : MediaAttachment
{
    public Guid PostId { get; set; }
    public Post? Post { get; set; }
}
