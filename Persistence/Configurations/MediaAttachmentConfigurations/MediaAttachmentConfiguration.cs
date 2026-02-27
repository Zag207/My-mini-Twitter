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

        builder.OwnsOne(m => m.PresignedUrl, owner =>
        {
            owner.Property(p => p.Url)
                .HasColumnName("PresignedUrl")
                .IsRequired();
            owner.Property(p => p.SetValueTime)
                .HasColumnName("PresignedSetTime")
                .IsRequired();
        });
        
        builder.Property(m => m.ContentType).IsRequired();
        builder.Property(m => m.S3Key).IsRequired();
        builder.Property(m => m.DisplayOrder).IsRequired();
    }
}