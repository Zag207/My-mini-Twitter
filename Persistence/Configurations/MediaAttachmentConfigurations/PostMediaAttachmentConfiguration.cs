using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTwitter.Domain;

namespace Persistence.Configurations;

public class PostMediaAttachmentConfiguration : IEntityTypeConfiguration<PostMediaAttachment>
{
    public void Configure(EntityTypeBuilder<PostMediaAttachment> builder)
    {
        builder.HasOne(x => x.Post)
            .WithMany(p => p.Medias)
            .HasForeignKey(x => x.PostId);

    }
}