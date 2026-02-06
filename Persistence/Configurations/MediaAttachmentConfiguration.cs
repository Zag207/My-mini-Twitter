using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTwitter.Domain;

namespace Persistence.Configurations;

public class MediaAttachmentConfiguration :  IEntityTypeConfiguration<MediaAttachment>
{
    public void Configure(EntityTypeBuilder<MediaAttachment> builder)
    {
        builder.HasKey(r => r.Id);
        
        builder.HasOne(m => m.Post)
            .WithMany(p => p.Medias)
            .HasForeignKey(m => m.PostId);
    }
}