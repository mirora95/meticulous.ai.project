using MeticulousErp.Application.Common;
using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Interfaces;

/// <summary>Application service that coordinates order use-cases.</summary>
public interface IOrderService
{
    /// <summary>Returns a paged, optionally searched list of orders.</summary>
    /// <param name="options">Search and paging options.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A page of orders.</returns>
    Task<PagedResult<Order>> GetOrdersAsync(QueryOptions options, CancellationToken cancellationToken = default);

    /// <summary>Retrieves a single order with its customer and line items loaded.</summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The order, or <see langword="null"/> if not found.</returns>
    Task<Order?> GetOrderAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates a new order, assigning an order number and capturing current product prices.</summary>
    /// <param name="order">The order to create.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The created order.</returns>
    /// <exception cref="System.InvalidOperationException">Thrown when the order has no line items.</exception>
    Task<Order> CreateOrderAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing order and replaces its line items.</summary>
    /// <param name="order">The order to update.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <exception cref="System.InvalidOperationException">Thrown when the order has no line items.</exception>
    Task UpdateOrderAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>Deletes an order by identifier.</summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns><see langword="true"/> if an order was deleted.</returns>
    Task<bool> DeleteOrderAsync(int id, CancellationToken cancellationToken = default);
}
