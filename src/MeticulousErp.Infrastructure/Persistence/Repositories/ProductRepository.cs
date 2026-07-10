using MeticulousErp.Application.Common;
using MeticulousErp.Application.Interfaces;
using MeticulousErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeticulousErp.Infrastructure.Persistence.Repositories;

/// <summary>EF Core repository for <see cref="Product"/> aggregates.</summary>
public sealed class ProductRepository : Repository<Product>, IProductRepository
{
    /// <summary>Initializes a new instance of the <see cref="ProductRepository"/> class.</summary>
    /// <param name="context">The database context.</param>
    public ProductRepository(AppDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<PagedResult<Product>> GetPagedAsync(QueryOptions options, CancellationToken cancellationToken = default)
    {
        var query = Set.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(options.Search))
        {
            var term = options.Search.Trim();
            query = query.Where(p =>
                EF.Functions.Like(p.Name, $"%{term}%") ||
                EF.Functions.Like(p.Sku, $"%{term}%") ||
                EF.Functions.Like(p.Category, $"%{term}%"));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((options.Page - 1) * options.PageSize)
            .Take(options.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Product>(items, totalCount, options.Page, options.PageSize);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetActiveAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<bool> SkuExistsAsync(string sku, int? excludeId = null, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking()
            .AnyAsync(p => p.Sku == sku && (excludeId == null || p.Id != excludeId), cancellationToken);

    /// <inheritdoc />
    public async Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        await Set.CountAsync(cancellationToken);
}
