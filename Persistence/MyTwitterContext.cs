using Microsoft.EntityFrameworkCore;
using MyTwitter.Domain;

namespace Persistence;

public class MyTwitterContext(DbContextOptions<MyTwitterContext> options) : DbContext(options)
{
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Dislike> Dislikes { get; set; }
    public DbSet<Follow> Follows { get; set; }
    public DbSet<Like> Likes { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<Repost> Reposts { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<MediaAttachment> MediaAttachments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(MyTwitterContext).Assembly);
    }
}