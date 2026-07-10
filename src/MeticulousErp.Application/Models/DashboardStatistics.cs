using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Models;

/// <summary>Aggregated figures presented on the dashboard.</summary>
public sealed class DashboardStatistics
{
    /// <summary>Gets or sets the total number of customers.</summary>
    public int CustomerCount { get; init; }

    /// <summary>Gets or sets the total number of products.</summary>
    public int ProductCount { get; init; }

    /// <summary>Gets or sets the total number of orders.</summary>
    public int OrderCount { get; init; }

    /// <summary>Gets or sets the total revenue across non-cancelled orders.</summary>
    public decimal TotalRevenue { get; init; }

    /// <summary>Gets or sets the most recently placed orders.</summary>
    public IReadOnlyList<Order> RecentOrders { get; init; } = [];

    /// <summary>Gets or sets the number of orders grouped by their status.</summary>
    public IReadOnlyDictionary<string, int> OrdersByStatus { get; init; } =
        new Dictionary<string, int>();
}
