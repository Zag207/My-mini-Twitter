using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTwitter.Domain;

namespace Persistence.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.Property(p => p.Text).HasDefaultValue(string.Empty);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(p => p.LikeCount).HasDefaultValue(0);
        builder.Property(p => p.DislikeCount).HasDefaultValue(0);
        builder.Property(p => p.RepostCount).HasDefaultValue(0);
    }
}