using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Tests.JwtAuthTests;

public class InMemoryDbFixture : IDisposable
{
    public MyTwitterContext Context => GetMyTwitterFixture();

    public MyTwitterContext GetMyTwitterFixture()
    {
        var dbOptions = new DbContextOptionsBuilder<MyTwitterContext>()
            .UseInMemoryDatabase(databaseName: $"TestDB_{Guid.NewGuid()}")
            .Options;
        
        return new MyTwitterContext(dbOptions);
    }
    
    public void Dispose() => Context.Dispose();
}