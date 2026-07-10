using MeticulousErp.Application.Common;
using MeticulousErp.Application.Interfaces;
using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Services;

/// <summary>Coordinates order use-cases: numbering, price capture and item validation.</summary>
public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    /// <summary>Initializes a new instance of the <see cref="OrderService"/> class.</summary>
    /// <param name="orderRepository">The order repository.</param>
    /// <param name="productRepository">The product repository used to capture unit prices.</param>
    public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    /// <inheritdoc />
    public Task<PagedResult<Order>> GetOrdersAsync(QueryOptions options, CancellationToken cancellationToken = default) =>
        _orderRepository.GetPagedAsync(options, cancellationToken);

    /// <inheritdoc />
    public Task<Order?> GetOrderAsync(int id, CancellationToken cancellationToken = default) =>
        _orderRepository.GetWithDetailsAsync(id, cancellationToken);

    /// <inheritdoc />
    public async Task<Order> CreateOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        await PrepareItemsAsync(order, cancellationToken);

        var sequence = await _orderRepository.GetMaxOrderSequenceAsync(cancellationToken) + 1;
        order.OrderNumber = $"ORD-{sequence:D5}";
        if (order.OrderDate == default)
            order.OrderDate = DateTime.UtcNow;

        return await _orderRepository.AddAsync(order, cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        await PrepareItemsAsync(order, cancellationToken);
        await _orderRepository.UpdateWithItemsAsync(order, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteOrderAsync(int id, CancellationToken cancellationToken = default) =>
        _orderRepository.DeleteAsync(id, cancellationToken);

    /// <summary>Validates line items and captures the current unit price for each product.</summary>
    private async Task PrepareItemsAsync(Order order, CancellationToken cancellationToken)
    {
        var items = order.Items?.Where(i => i.ProductId > 0 && i.Quantity > 0).ToList() ?? [];
        if (items.Count == 0)
            throw new InvalidOperationException("An order must contain at least one line item.");

        foreach (var item in items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, cancellationToken)
                ?? throw new InvalidOperationException($"Product {item.ProductId} does not exist.");
            item.UnitPrice = product.Price;
        }

        order.Items = items;
    }
}
