using Microsoft.EntityFrameworkCore;
using MyTwitter.Domain;

namespace Persistence;

public class MyTwitterContext(DbContextOptions<MyTwitterContext> options) : DbContext(options)
{
    DbSet<Comment>? Comments { get; set; }
    DbSet<Dislike>? Dislikes { get; set; }
    DbSet<Follow>? Follows { get; set; }
    DbSet<Like>? Likes { get; set; }
    DbSet<MediaForPost>? MediaForPost { get; set; }
    DbSet<Post>? Posts { get; set; }
    DbSet<Repost>? Reposts { get; set; }
    DbSet<User>? Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(MyTwitterContext).Assembly);
    }
}