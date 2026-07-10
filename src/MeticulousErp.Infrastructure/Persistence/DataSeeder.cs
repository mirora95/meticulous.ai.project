using MeticulousErp.Domain.Entities;
using MeticulousErp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MeticulousErp.Infrastructure.Persistence;

/// <summary>
/// Seeds the database with a deterministic set of demo data. The data is intentionally
/// stable across runs so that visual regression snapshots remain reproducible.
/// </summary>
public static class DataSeeder
{
    private static readonly string[] FirstNames =
    [
        "Ava", "Liam", "Olivia", "Noah", "Emma", "Ethan", "Sophia", "Mason", "Isabella", "Lucas",
        "Mia", "Logan", "Amelia", "Elijah", "Harper", "James", "Evelyn", "Benjamin", "Abigail", "Henry"
    ];

    private static readonly string[] LastNames =
    [
        "Anderson", "Brooks", "Carter", "Diaz", "Evans", "Foster", "Garcia", "Hughes", "Ingram", "Jenkins",
        "Khan", "Lopez", "Morgan", "Nguyen", "Owens", "Patel", "Quinn", "Reed", "Silva", "Turner"
    ];

    private static readonly string[] Companies =
    [
        "Northwind Traders", "Contoso Ltd", "Fabrikam Inc", "Adventure Works", "Tailspin Toys",
        "Wingtip Toys", "Proseware Inc", "Litware Inc", "Fourth Coffee", "Graphic Design Institute",
        "Blue Yonder Airlines", "Coho Vineyard", "Alpine Ski House", "Margie's Travel", "Lucerne Publishing",
        "Wide World Importers", "Trey Research", "The Phone Company", "City Power & Light", "School of Fine Art"
    ];

    private static readonly (string City, string Country)[] Locations =
    [
        ("New York", "United States"), ("London", "United Kingdom"), ("Berlin", "Germany"),
        ("Paris", "France"), ("Toronto", "Canada"), ("Sydney", "Australia"), ("Tokyo", "Japan"),
        ("Amsterdam", "Netherlands"), ("Madrid", "Spain"), ("Stockholm", "Sweden")
    ];

    private static readonly string[] ProductCategories =
    [
        "Office", "Electronics", "Furniture", "Stationery", "Hardware", "Accessories"
    ];

    private static readonly string[] ProductNouns =
    [
        "Desk Lamp", "Wireless Mouse", "Mechanical Keyboard", "Monitor Stand", "USB-C Hub",
        "Notebook", "Ballpoint Pen", "Office Chair", "Standing Desk", "Webcam",
        "Headset", "Laptop Sleeve", "Cable Organizer", "Whiteboard", "Desk Organizer",
        "Ergonomic Footrest", "Document Scanner", "Label Printer", "Power Strip", "Surge Protector",
        "Sticky Notes", "Stapler", "Paper Shredder", "Filing Cabinet", "Bookshelf",
        "Task Light", "Docking Station", "Portable SSD", "Bluetooth Speaker", "Desk Pad"
    ];

    /// <summary>
    /// Ensures the database exists and, if empty, populates it with demo customers, products and orders.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="logger">A logger for reporting seeding progress.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    public static async Task SeedAsync(AppDbContext context, ILogger logger, CancellationToken cancellationToken = default)
    {
        await context.Database.EnsureCreatedAsync(cancellationToken);

        if (await context.Customers.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Database already contains data; skipping seed.");
            return;
        }

        logger.LogInformation("Seeding demo data...");

        var customers = BuildCustomers();
        await context.Customers.AddRangeAsync(customers, cancellationToken);

        var products = BuildProducts();
        await context.Products.AddRangeAsync(products, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        var orders = BuildOrders(customers, products);
        await context.Orders.AddRangeAsync(orders, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Seed complete: {Customers} customers, {Products} products, {Orders} orders.",
            customers.Count, products.Count, orders.Count);
    }

    private static List<Customer> BuildCustomers()
    {
        var customers = new List<Customer>(20);
        for (var i = 0; i < 20; i++)
        {
            var first = FirstNames[i % FirstNames.Length];
            var last = LastNames[i % LastNames.Length];
            var location = Locations[i % Locations.Length];
            var status = (CustomerStatus)(i % 3);

            customers.Add(new Customer
            {
                Name = $"{first} {last}",
                Company = Companies[i % Companies.Length],
                Email = $"{first.ToLowerInvariant()}.{last.ToLowerInvariant()}@example.com",
                Phone = $"+1-555-{1000 + i:D4}",
                City = location.City,
                Country = location.Country,
                Status = status
            });
        }

        return customers;
    }

    private static List<Product> BuildProducts()
    {
        var products = new List<Product>(30);
        for (var i = 0; i < 30; i++)
        {
            var name = ProductNouns[i % ProductNouns.Length];
            var price = Math.Round(9.99m + i * 7.5m, 2);

            products.Add(new Product
            {
                Name = name,
                Sku = $"SKU-{1000 + i}",
                Category = ProductCategories[i % ProductCategories.Length],
                Description = $"High-quality {name.ToLowerInvariant()} for the modern workspace.",
                Price = price,
                StockQuantity = i switch
                {
                    _ when i % 6 == 0 => 0, // out of stock
                    _ when i % 5 == 0 => 4, // low stock
                    _ => 25 + (i * 13 % 200)
                },
                IsActive = i % 9 != 0
            });
        }

        return products;
    }

    private static List<Order> BuildOrders(IReadOnlyList<Customer> customers, IReadOnlyList<Product> products)
    {
        var orders = new List<Order>(15);
        var baseDate = new DateTime(2025, 1, 6, 0, 0, 0, DateTimeKind.Utc);

        for (var i = 0; i < 15; i++)
        {
            var customer = customers[i % customers.Count];
            var status = (OrderStatus)(i % 5);
            var lineCount = 1 + (i % 3);

            var items = new List<OrderItem>(lineCount);
            for (var j = 0; j < lineCount; j++)
            {
                var product = products[(i * 3 + j) % products.Count];
                items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = 1 + ((i + j) % 5),
                    UnitPrice = product.Price
                });
            }

            orders.Add(new Order
            {
                OrderNumber = $"ORD-{(i + 1):D5}",
                CustomerId = customer.Id,
                OrderDate = baseDate.AddDays(i * 3),
                Status = status,
                Items = items
            });
        }

        return orders;
    }
}
