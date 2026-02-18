namespace Application.Common.DTO;

public class AvatarAttachmentInfo
{
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public Stream AvatarStream { get; set; } = null!;
}