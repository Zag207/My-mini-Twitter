using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Persistence;

public class MyTwitterContextFactory : IDesignTimeDbContextFactory<MyTwitterContext>
{
    public MyTwitterContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MyTwitterContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=mytwitter;Username=postgres;Password=postgres;"
            );

        return new MyTwitterContext(optionsBuilder.Options);
    }
}