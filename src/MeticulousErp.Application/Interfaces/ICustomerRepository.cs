using MeticulousErp.Application.Common;
using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Interfaces;

/// <summary>Repository for <see cref="Customer"/> aggregates.</summary>
public interface ICustomerRepository : IRepository<Customer>
{
    /// <summary>Returns a paged, optionally searched list of customers ordered by name.</summary>
    /// <param name="options">Search and paging options.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A page of customers.</returns>
    Task<PagedResult<Customer>> GetPagedAsync(QueryOptions options, CancellationToken cancellationToken = default);

    /// <summary>Determines whether the supplied email is already used by another customer.</summary>
    /// <param name="email">The email to test.</param>
    /// <param name="excludeId">An optional customer id to exclude from the check (for edits).</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns><see langword="true"/> if the email is already taken.</returns>
    Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default);

    /// <summary>Gets the total number of customers.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The customer count.</returns>
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
