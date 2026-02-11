using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTwitter.Domain;

namespace Persistence.Configurations.MediaAttachmentConfigurations;

public class MediaAttachmentConfiguration :  IEntityTypeConfiguration<MediaAttachment>
{
    public void Configure(EntityTypeBuilder<MediaAttachment> builder)
    {
        builder.HasKey(r => r.Id);

        builder.HasDiscriminator<MediaAttachmentDiscriminatorType>("Discriminator")
            .HasValue<AvatarMediaAttachment>(MediaAttachmentDiscriminatorType.UserAvatar)
            .HasValue<PostMediaAttachment>(MediaAttachmentDiscriminatorType.PostAttachment);

        builder.Property(m => m.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}