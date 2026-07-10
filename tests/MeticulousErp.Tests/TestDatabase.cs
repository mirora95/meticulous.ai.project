using MeticulousErp.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MeticulousErp.Tests;

/// <summary>
/// Provides an isolated, in-memory SQLite database for a single test. The underlying connection is
/// kept open for the lifetime of the instance so the schema and data persist across contexts.
/// </summary>
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    /// <summary>Initializes a new instance of the <see cref="TestDatabase"/> class and creates the schema.</summary>
    public TestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    /// <summary>Creates a fresh <see cref="AppDbContext"/> sharing this database's connection.</summary>
    /// <returns>A new database context.</returns>
    public AppDbContext CreateContext() => new(_options);

    /// <inheritdoc />
    public void Dispose() => _connection.Dispose();
}
