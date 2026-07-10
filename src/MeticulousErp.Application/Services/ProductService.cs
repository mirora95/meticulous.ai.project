using MeticulousErp.Application.Common;
using MeticulousErp.Application.Interfaces;
using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Services;

/// <summary>Coordinates product use-cases and enforces SKU uniqueness.</summary>
public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    /// <summary>Initializes a new instance of the <see cref="ProductService"/> class.</summary>
    /// <param name="repository">The product repository.</param>
    public ProductService(IProductRepository repository) => _repository = repository;

    /// <inheritdoc />
    public Task<PagedResult<Product>> GetProductsAsync(QueryOptions options, CancellationToken cancellationToken = default) =>
        _repository.GetPagedAsync(options, cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default) =>
        _repository.GetActiveAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Product?> GetProductAsync(int id, CancellationToken cancellationToken = default) =>
        _repository.GetByIdAsync(id, cancellationToken);

    /// <inheritdoc />
    public async Task<Product> CreateProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        product.Sku = product.Sku.Trim();
        if (await _repository.SkuExistsAsync(product.Sku, null, cancellationToken))
            throw new InvalidOperationException($"A product with SKU '{product.Sku}' already exists.");

        return await _repository.AddAsync(product, cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        product.Sku = product.Sku.Trim();
        if (await _repository.SkuExistsAsync(product.Sku, product.Id, cancellationToken))
            throw new InvalidOperationException($"A product with SKU '{product.Sku}' already exists.");

        await _repository.UpdateAsync(product, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken = default) =>
        _repository.DeleteAsync(id, cancellationToken);
}
