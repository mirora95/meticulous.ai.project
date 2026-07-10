using MeticulousErp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace MeticulousErp.Tests;

/// <summary>Tests that <see cref="DataSeeder"/> produces the required demo dataset.</summary>
public sealed class DataSeederTests : IDisposable
{
    private readonly TestDatabase _db = new();

    [Fact]
    public async Task SeedAsync_CreatesRequiredCounts()
    {
        await using (var context = _db.CreateContext())
            await DataSeeder.SeedAsync(context, NullLogger.Instance);

        await using var verify = _db.CreateContext();
        Assert.Equal(20, await verify.Customers.CountAsync());
        Assert.Equal(30, await verify.Products.CountAsync());
        Assert.Equal(15, await verify.Orders.CountAsync());
        Assert.True(await verify.OrderItems.AnyAsync());
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent()
    {
        await using (var first = _db.CreateContext())
            await DataSeeder.SeedAsync(first, NullLogger.Instance);
        await using (var second = _db.CreateContext())
            await DataSeeder.SeedAsync(second, NullLogger.Instance);

        await using var verify = _db.CreateContext();
        Assert.Equal(20, await verify.Customers.CountAsync());
    }

    public void Dispose() => _db.Dispose();
}
