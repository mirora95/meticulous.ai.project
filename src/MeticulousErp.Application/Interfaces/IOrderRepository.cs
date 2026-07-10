using MeticulousErp.Application.Common;
using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Interfaces;

/// <summary>Repository for <see cref="Order"/> aggregates, including their line items.</summary>
public interface IOrderRepository : IRepository<Order>
{
    /// <summary>Returns a paged, optionally searched list of orders with customer and items loaded.</summary>
    /// <param name="options">Search and paging options.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A page of orders.</returns>
    Task<PagedResult<Order>> GetPagedAsync(QueryOptions options, CancellationToken cancellationToken = default);

    /// <summary>Retrieves a single order with its customer and line items (including products) loaded.</summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The order, or <see langword="null"/> if it does not exist.</returns>
    Task<Order?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Updates an order's scalar fields and fully replaces its line items.</summary>
    /// <param name="order">The order carrying the desired state and line items.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <exception cref="System.InvalidOperationException">Thrown when the order does not exist.</exception>
    Task UpdateWithItemsAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>Gets the highest numeric suffix currently used by any order number.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The maximum order sequence number, or 0 when there are no orders.</returns>
    Task<int> GetMaxOrderSequenceAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the total number of orders.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The order count.</returns>
    Task<int> CountAsync(CancellationToken cancellationToken = default);

    /// <summary>Calculates the summed revenue across orders that are not cancelled.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The total revenue.</returns>
    Task<decimal> GetTotalRevenueAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the most recently placed orders with customer information loaded.</summary>
    /// <param name="count">The maximum number of orders to return.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A read-only list of recent orders.</returns>
    Task<IReadOnlyList<Order>> GetRecentAsync(int count, CancellationToken cancellationToken = default);
}
