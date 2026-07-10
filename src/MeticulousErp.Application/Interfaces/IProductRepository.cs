using MeticulousErp.Application.Common;
using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Interfaces;

/// <summary>Repository for <see cref="Product"/> aggregates.</summary>
public interface IProductRepository : IRepository<Product>
{
    /// <summary>Returns a paged, optionally searched list of products ordered by name.</summary>
    /// <param name="options">Search and paging options.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A page of products.</returns>
    Task<PagedResult<Product>> GetPagedAsync(QueryOptions options, CancellationToken cancellationToken = default);

    /// <summary>Returns all active products, ordered by name, for selection lists.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A read-only list of active products.</returns>
    Task<IReadOnlyList<Product>> GetActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>Determines whether the supplied SKU is already used by another product.</summary>
    /// <param name="sku">The SKU to test.</param>
    /// <param name="excludeId">An optional product id to exclude from the check (for edits).</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns><see langword="true"/> if the SKU is already taken.</returns>
    Task<bool> SkuExistsAsync(string sku, int? excludeId = null, CancellationToken cancellationToken = default);

    /// <summary>Gets the total number of products.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The product count.</returns>
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
