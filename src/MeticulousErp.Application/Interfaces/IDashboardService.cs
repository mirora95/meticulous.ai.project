using MeticulousErp.Application.Models;

namespace MeticulousErp.Application.Interfaces;

/// <summary>Application service that produces aggregated dashboard figures.</summary>
public interface IDashboardService
{
    /// <summary>Computes the statistics shown on the dashboard.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The aggregated dashboard statistics.</returns>
    Task<DashboardStatistics> GetStatisticsAsync(CancellationToken cancellationToken = default);
}
