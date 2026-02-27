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
    
    //Потом удалить
    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ValidateAllDateTimesAreUtc();           // ← хук для асинхронной версии
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
    
    private void ValidateAllDateTimesAreUtc()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);

        foreach (var entry in entries)
        {
            var dateProperties = entry.Properties
                .Where(p => p.Metadata.ClrType == typeof(DateTime) ||
                            p.Metadata.ClrType == typeof(DateTime?));

            foreach (var prop in dateProperties)
            {
                var value = prop.CurrentValue as DateTime?;

                if (value.HasValue)
                {
                    var kind = value.Value.Kind;

                    if (kind != DateTimeKind.Utc)
                    {
                        throw new InvalidOperationException(
                            $"Обнаружен DateTime не в UTC! " +
                            $"Сущность: {entry.Entity.GetType().Name}, " +
                            $"Свойство: {prop.Metadata.Name}, " +
                            $"Kind: {kind}, Значение: {value.Value}");
                    }
                }
            }
        }
    }
    //--------------------------------------------
}