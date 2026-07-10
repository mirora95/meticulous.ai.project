using MeticulousErp.Application.Services;
using MeticulousErp.Domain.Entities;
using MeticulousErp.Domain.Enums;
using MeticulousErp.Infrastructure.Persistence.Repositories;

namespace MeticulousErp.Tests;

/// <summary>Tests for <see cref="OrderService"/> covering numbering, price capture and item replacement.</summary>
public sealed class OrderServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    private OrderService CreateService() =>
        new(new OrderRepository(_db.CreateContext()), new ProductRepository(_db.CreateContext()));

    private async Task<(Customer customer, Product a, Product b)> SeedAsync()
    {
        await using var context = _db.CreateContext();
        var customer = new Customer
        {
            Name = "Buyer", Company = "Acme", Email = "buyer@example.com",
            City = "City", Country = "Country", Status = CustomerStatus.Active
        };
        var a = new Product { Name = "A", Sku = "A-1", Category = "Office", Price = 10m, StockQuantity = 5, IsActive = true };
        var b = new Product { Name = "B", Sku = "B-1", Category = "Office", Price = 25m, StockQuantity = 5, IsActive = true };
        context.AddRange(customer, a, b);
        await context.SaveChangesAsync();
        return (customer, a, b);
    }

    [Fact]
    public async Task CreateOrderAsync_AssignsOrderNumberAndCapturesPrices()
    {
        var (customer, a, b) = await SeedAsync();
        var service = CreateService();

        var order = new Order
        {
            CustomerId = customer.Id,
            Status = OrderStatus.Pending,
            Items = new List<OrderItem>
            {
                new() { ProductId = a.Id, Quantity = 2 },
                new() { ProductId = b.Id, Quantity = 1 }
            }
        };

        var created = await service.CreateOrderAsync(order);

        Assert.Equal("ORD-00001", created.OrderNumber);
        Assert.Equal(45m, created.TotalAmount); // (2 * 10) + (1 * 25)
        Assert.All(created.Items, i => Assert.True(i.UnitPrice > 0));
    }

    [Fact]
    public async Task CreateOrderAsync_SecondOrder_IncrementsNumber()
    {
        var (customer, a, _) = await SeedAsync();
        var service = CreateService();

        await service.CreateOrderAsync(new Order
        {
            CustomerId = customer.Id,
            Items = new List<OrderItem> { new() { ProductId = a.Id, Quantity = 1 } }
        });
        var second = await service.CreateOrderAsync(new Order
        {
            CustomerId = customer.Id,
            Items = new List<OrderItem> { new() { ProductId = a.Id, Quantity = 1 } }
        });

        Assert.Equal("ORD-00002", second.OrderNumber);
    }

    [Fact]
    public async Task CreateOrderAsync_WithoutItems_Throws()
    {
        var (customer, _, _) = await SeedAsync();
        var service = CreateService();

        var order = new Order { CustomerId = customer.Id, Items = new List<OrderItem>() };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateOrderAsync(order));
    }

    [Fact]
    public async Task UpdateOrderAsync_ReplacesLineItems()
    {
        var (customer, a, b) = await SeedAsync();
        var service = CreateService();

        var created = await service.CreateOrderAsync(new Order
        {
            CustomerId = customer.Id,
            Items = new List<OrderItem> { new() { ProductId = a.Id, Quantity = 1 } }
        });

        var edit = new Order
        {
            Id = created.Id,
            CustomerId = customer.Id,
            Status = OrderStatus.Shipped,
            Items = new List<OrderItem> { new() { ProductId = b.Id, Quantity = 3 } }
        };
        await service.UpdateOrderAsync(edit);

        var reloaded = await service.GetOrderAsync(created.Id);
        Assert.NotNull(reloaded);
        Assert.Single(reloaded!.Items);
        Assert.Equal(b.Id, reloaded.Items.First().ProductId);
        Assert.Equal(75m, reloaded.TotalAmount); // 3 * 25
        Assert.Equal(OrderStatus.Shipped, reloaded.Status);
    }

    public void Dispose() => _db.Dispose();
}
