using MeticulousErp.Application.Interfaces;
using MeticulousErp.Application.Models;
using MeticulousErp.Domain.Enums;

namespace MeticulousErp.Application.Services;

/// <summary>Produces aggregated figures for the dashboard from the underlying repositories.</summary>
public sealed class DashboardService : IDashboardService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;

    /// <summary>Initializes a new instance of the <see cref="DashboardService"/> class.</summary>
    /// <param name="customerRepository">The customer repository.</param>
    /// <param name="productRepository">The product repository.</param>
    /// <param name="orderRepository">The order repository.</param>
    public DashboardService(
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IOrderRepository orderRepository)
    {
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
    }

    /// <inheritdoc />
    public async Task<DashboardStatistics> GetStatisticsAsync(CancellationToken cancellationToken = default)
    {
        var customerCount = await _customerRepository.CountAsync(cancellationToken);
        var productCount = await _productRepository.CountAsync(cancellationToken);
        var orderCount = await _orderRepository.CountAsync(cancellationToken);
        var revenue = await _orderRepository.GetTotalRevenueAsync(cancellationToken);
        var recentOrders = await _orderRepository.GetRecentAsync(5, cancellationToken);

        var ordersByStatus = Enum.GetValues<OrderStatus>()
            .ToDictionary(status => status.ToString(), _ => 0);
        foreach (var order in await _orderRepository.GetAllAsync(cancellationToken))
            ordersByStatus[order.Status.ToString()]++;

        return new DashboardStatistics
        {
            CustomerCount = customerCount,
            ProductCount = productCount,
            OrderCount = orderCount,
            TotalRevenue = revenue,
            RecentOrders = recentOrders,
            OrdersByStatus = ordersByStatus
        };
    }
}
