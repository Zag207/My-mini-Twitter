using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTwitter.Domain;

namespace Persistence.Configurations;

public class RepostConfiguration :  IEntityTypeConfiguration<Repost>
{
    public void Configure(EntityTypeBuilder<Repost> builder)
    {
        builder.HasKey(r => r.Id);

        builder.HasOne(r => r.User)
            .WithMany(u => u.Reposts)
            .HasForeignKey(r => r.UserId);
        
        builder.HasOne(r => r.Post)
            .WithOne(p => p.RepostPost)
            .HasForeignKey<Repost>(r => r.PostId);
        
        builder.HasOne(r => r.RepostedPost)
            .WithMany(p => p.Reposts)
            .HasForeignKey(r => r.RepostedPostId);
    }
}