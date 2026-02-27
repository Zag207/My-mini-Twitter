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

public class MediaUrl
{
    public DateTime SetValueTime { get; private set; }
    public string Url { get; private set; } = null!;
    
    public MediaUrl(){}

    public MediaUrl(string mediaUrl)
    {
        Url =  mediaUrl;
        SetValueTime = DateTime.UtcNow;
    }

    public string? GetPresignedUrl()
    {
        var diff = DateTime.UtcNow - SetValueTime;

        if (diff.Milliseconds < TimeSpan.FromDays(4).TotalMilliseconds)
            return Url;
            
        return null;
    }

    public void RefreshUrl(string newUrl)
    {
        Url = newUrl;
        SetValueTime = DateTime.UtcNow;
    }
}

public abstract class MediaAttachment
{
    public Guid Id { get; set; }
    public MediaAttachmentType MediaType { get; set; }
    public string S3Key { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public string ContentType { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public MediaUrl? PresignedUrl { get; set; } 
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
