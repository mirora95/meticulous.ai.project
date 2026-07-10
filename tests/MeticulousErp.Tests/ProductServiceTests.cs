using MeticulousErp.Application.Common;
using MeticulousErp.Application.Services;
using MeticulousErp.Domain.Entities;
using MeticulousErp.Infrastructure.Persistence.Repositories;

namespace MeticulousErp.Tests;

/// <summary>Tests for <see cref="ProductService"/> covering uniqueness, active filtering and search.</summary>
public sealed class ProductServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    private ProductService CreateService() =>
        new(new ProductRepository(_db.CreateContext()));

    private static Product NewProduct(string name = "Widget", string sku = "SKU-1", bool active = true) => new()
    {
        Name = name,
        Sku = sku,
        Category = "Office",
        Price = 9.99m,
        StockQuantity = 10,
        IsActive = active
    };

    [Fact]
    public async Task CreateProductAsync_DuplicateSku_Throws()
    {
        var service = CreateService();
        await service.CreateProductAsync(NewProduct(sku: "SKU-DUP"));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateProductAsync(NewProduct(name: "Other", sku: "SKU-DUP")));
    }

    [Fact]
    public async Task GetActiveProductsAsync_ExcludesInactive()
    {
        var service = CreateService();
        await service.CreateProductAsync(NewProduct(name: "Active", sku: "A-1", active: true));
        await service.CreateProductAsync(NewProduct(name: "Inactive", sku: "I-1", active: false));

        var active = await service.GetActiveProductsAsync();

        Assert.Single(active);
        Assert.Equal("Active", active[0].Name);
    }

    [Fact]
    public async Task GetProductsAsync_Search_MatchesSku()
    {
        var service = CreateService();
        await service.CreateProductAsync(NewProduct(name: "Alpha", sku: "ABC-100"));
        await service.CreateProductAsync(NewProduct(name: "Beta", sku: "XYZ-200"));

        var result = await service.GetProductsAsync(new QueryOptions { Search = "XYZ" });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Beta", result.Items[0].Name);
    }

    [Fact]
    public async Task UpdateProductAsync_UpdatesFields()
    {
        var service = CreateService();
        var created = await service.CreateProductAsync(NewProduct());

        created.Price = 42.50m;
        created.StockQuantity = 99;
        await service.UpdateProductAsync(created);

        var reloaded = await service.GetProductAsync(created.Id);
        Assert.NotNull(reloaded);
        Assert.Equal(42.50m, reloaded!.Price);
        Assert.Equal(99, reloaded.StockQuantity);
    }

    public void Dispose() => _db.Dispose();
}
