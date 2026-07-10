using MeticulousErp.Application.Common;
using MeticulousErp.Application.Interfaces;
using MeticulousErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeticulousErp.Infrastructure.Persistence.Repositories;

/// <summary>EF Core repository for <see cref="Customer"/> aggregates.</summary>
public sealed class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    /// <summary>Initializes a new instance of the <see cref="CustomerRepository"/> class.</summary>
    /// <param name="context">The database context.</param>
    public CustomerRepository(AppDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<PagedResult<Customer>> GetPagedAsync(QueryOptions options, CancellationToken cancellationToken = default)
    {
        var query = Set.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(options.Search))
        {
            var term = options.Search.Trim();
            query = query.Where(c =>
                EF.Functions.Like(c.Name, $"%{term}%") ||
                EF.Functions.Like(c.Company, $"%{term}%") ||
                EF.Functions.Like(c.Email, $"%{term}%") ||
                EF.Functions.Like(c.City, $"%{term}%") ||
                EF.Functions.Like(c.Country, $"%{term}%"));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.Name)
            .Skip((options.Page - 1) * options.PageSize)
            .Take(options.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Customer>(items, totalCount, options.Page, options.PageSize);
    }

    /// <inheritdoc />
    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking()
            .AnyAsync(c => c.Email == email && (excludeId == null || c.Id != excludeId), cancellationToken);

    /// <inheritdoc />
    public async Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        await Set.CountAsync(cancellationToken);
}
