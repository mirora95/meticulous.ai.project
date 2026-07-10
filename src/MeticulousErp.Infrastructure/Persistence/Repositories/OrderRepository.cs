using MeticulousErp.Application.Common;
using MeticulousErp.Application.Interfaces;
using MeticulousErp.Domain.Entities;
using MeticulousErp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MeticulousErp.Infrastructure.Persistence.Repositories;

/// <summary>EF Core repository for <see cref="Order"/> aggregates.</summary>
public sealed class OrderRepository : Repository<Order>, IOrderRepository
{
    /// <summary>Initializes a new instance of the <see cref="OrderRepository"/> class.</summary>
    /// <param name="context">The database context.</param>
    public OrderRepository(AppDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<PagedResult<Order>> GetPagedAsync(QueryOptions options, CancellationToken cancellationToken = default)
    {
        var query = Set.AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(options.Search))
        {
            var term = options.Search.Trim();
            query = query.Where(o =>
                EF.Functions.Like(o.OrderNumber, $"%{term}%") ||
                (o.Customer != null && EF.Functions.Like(o.Customer.Name, $"%{term}%")) ||
                (o.Customer != null && EF.Functions.Like(o.Customer.Company, $"%{term}%")));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id)
            .Skip((options.Page - 1) * options.PageSize)
            .Take(options.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Order>(items, totalCount, options.Page, options.PageSize);
    }

    /// <inheritdoc />
    public async Task<Order?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default) =>
        await Set
            .Include(o => o.Customer)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task UpdateWithItemsAsync(Order order, CancellationToken cancellationToken = default)
    {
        var existing = await Set
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == order.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Order {order.Id} was not found.");

        existing.CustomerId = order.CustomerId;
        existing.OrderDate = order.OrderDate;
        existing.Status = order.Status;

        Context.OrderItems.RemoveRange(existing.Items);
        existing.Items.Clear();
        foreach (var item in order.Items)
        {
            existing.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }

        await Context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> GetMaxOrderSequenceAsync(CancellationToken cancellationToken = default)
    {
        // Order numbers use the form ORD-00001; extract and take the maximum numeric suffix.
        var numbers = await Set.AsNoTracking()
            .Select(o => o.OrderNumber)
            .ToListAsync(cancellationToken);

        var max = 0;
        foreach (var number in numbers)
        {
            var dashIndex = number.LastIndexOf('-');
            if (dashIndex >= 0 && int.TryParse(number[(dashIndex + 1)..], out var value) && value > max)
                max = value;
        }

        return max;
    }

    /// <inheritdoc />
    public async Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        await Set.CountAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<decimal> GetTotalRevenueAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking()
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SelectMany(o => o.Items)
            .SumAsync(i => (decimal?)(i.Quantity * i.UnitPrice), cancellationToken) ?? 0m;

    /// <inheritdoc />
    public async Task<IReadOnlyList<Order>> GetRecentAsync(int count, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id)
            .Take(count)
            .ToListAsync(cancellationToken);
}
