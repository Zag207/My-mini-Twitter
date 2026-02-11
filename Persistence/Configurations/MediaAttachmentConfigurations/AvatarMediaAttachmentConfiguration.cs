using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTwitter.Domain;

namespace Persistence.Configurations;

public class AvatarMediaAttachmentConfiguration : IEntityTypeConfiguration<AvatarMediaAttachment>
{
    public void Configure(EntityTypeBuilder<AvatarMediaAttachment> builder)
    {
        builder.HasOne(x => x.User)
            .WithOne(x => x.AvatarImageAttachment)
            .HasForeignKey<AvatarMediaAttachment>(x => x.UserId);
    }
}