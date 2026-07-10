using MeticulousErp.Application.Common;
using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Interfaces;

/// <summary>Application service that coordinates product use-cases.</summary>
public interface IProductService
{
    /// <summary>Returns a paged, optionally searched list of products.</summary>
    /// <param name="options">Search and paging options.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A page of products.</returns>
    Task<PagedResult<Product>> GetProductsAsync(QueryOptions options, CancellationToken cancellationToken = default);

    /// <summary>Returns all active products for use in selection lists.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A read-only list of active products.</returns>
    Task<IReadOnlyList<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default);

    /// <summary>Retrieves a single product by identifier.</summary>
    /// <param name="id">The product identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The product, or <see langword="null"/> if not found.</returns>
    Task<Product?> GetProductAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates a new product.</summary>
    /// <param name="product">The product to create.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The created product.</returns>
    /// <exception cref="System.InvalidOperationException">Thrown when the SKU is already in use.</exception>
    Task<Product> CreateProductAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing product.</summary>
    /// <param name="product">The product to update.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <exception cref="System.InvalidOperationException">Thrown when the SKU is already in use by another product.</exception>
    Task UpdateProductAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Deletes a product by identifier.</summary>
    /// <param name="id">The product identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns><see langword="true"/> if a product was deleted.</returns>
    Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken = default);
}
