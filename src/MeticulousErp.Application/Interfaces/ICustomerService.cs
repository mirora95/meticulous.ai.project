using MeticulousErp.Application.Common;
using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Interfaces;

/// <summary>Application service that coordinates customer use-cases.</summary>
public interface ICustomerService
{
    /// <summary>Returns a paged, optionally searched list of customers.</summary>
    /// <param name="options">Search and paging options.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A page of customers.</returns>
    Task<PagedResult<Customer>> GetCustomersAsync(QueryOptions options, CancellationToken cancellationToken = default);

    /// <summary>Retrieves a single customer by identifier.</summary>
    /// <param name="id">The customer identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The customer, or <see langword="null"/> if not found.</returns>
    Task<Customer?> GetCustomerAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates a new customer.</summary>
    /// <param name="customer">The customer to create.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The created customer.</returns>
    /// <exception cref="System.InvalidOperationException">Thrown when the email is already in use.</exception>
    Task<Customer> CreateCustomerAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing customer.</summary>
    /// <param name="customer">The customer to update.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <exception cref="System.InvalidOperationException">Thrown when the email is already in use by another customer.</exception>
    Task UpdateCustomerAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>Deletes a customer by identifier.</summary>
    /// <param name="id">The customer identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns><see langword="true"/> if a customer was deleted.</returns>
    Task<bool> DeleteCustomerAsync(int id, CancellationToken cancellationToken = default);
}
