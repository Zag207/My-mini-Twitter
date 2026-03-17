using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Testcontainers.PostgreSql;
using Xunit;

namespace Tests.Shared;

public class PostgresFixture : IAsyncLifetime
{
    public PostgreSqlContainer Postgres { get; } = new PostgreSqlBuilder()
        .WithImage("postgres:15.15-alpine3.23")
        .WithDatabase("db")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();
    
    public string PostgresConnectionString => Postgres.GetConnectionString();
    
    public MyTwitterContext? DbContext;
    
    public async Task<MyTwitterContext> GetDbContextAsync()
    {
        if (DbContext != null) return DbContext;

        var options = new DbContextOptionsBuilder<MyTwitterContext>()
            .UseNpgsql(PostgresConnectionString)
            .Options;
        
        DbContext = new MyTwitterContext(options);

        await DbContext.Database.MigrateAsync();
        return DbContext;
    }
    
    public async Task ResetStateAsync()
    {
        await DbContext.Database.EnsureDeletedAsync();
        await DbContext.Database.MigrateAsync();
    }
    
    public async ValueTask DisposeAsync()
    {
        await Task.WhenAll(
            Postgres.StopAsync(),
            DbContext?.DisposeAsync().AsTask() ?? Task.CompletedTask
        );
    }

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(Postgres.StartAsync());
        await GetDbContextAsync();
    }
}