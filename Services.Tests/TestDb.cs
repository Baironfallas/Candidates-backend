using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Services.Data;

namespace Services.Tests;

// SQLite in-memory database: real SQL translation (unlike the EF InMemory provider), fresh per test.
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection;

    public AppDbContext Context { get; }

    public TestDb()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        Context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options);
        Context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
