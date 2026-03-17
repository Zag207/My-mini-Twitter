using System;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Tests.Shared;

public class InMemoryDbFixture : IDisposable
{
    public MyTwitterContext DbContext => GetMyTwitterFixture();

    public MyTwitterContext GetMyTwitterFixture()
    {
        var dbOptions = new DbContextOptionsBuilder<MyTwitterContext>()
            .UseInMemoryDatabase(databaseName: $"TestDB_{Guid.NewGuid()}")
            .Options;
        
        return new MyTwitterContext(dbOptions);
    }
    
    public void Dispose() => DbContext.Dispose();
}