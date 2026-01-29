using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTwitter.Domain;

namespace Persistence.Configurations;

public class MediaForPostConfiguration :  IEntityTypeConfiguration<MediaForPost>
{
    public void Configure(EntityTypeBuilder<MediaForPost> builder)
    {
        builder.HasKey(r => r.Id);
        
        builder.HasOne(m => m.Post)
            .WithOne(p => p.Media)
            .HasForeignKey<MediaForPost>(m => m.PostId);
    }
}