using MeticulousErp.Application.Common;
using MeticulousErp.Application.Interfaces;
using MeticulousErp.Domain.Entities;

namespace MeticulousErp.Application.Services;

/// <summary>Coordinates customer use-cases and enforces cross-cutting rules such as email uniqueness.</summary>
public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    /// <summary>Initializes a new instance of the <see cref="CustomerService"/> class.</summary>
    /// <param name="repository">The customer repository.</param>
    public CustomerService(ICustomerRepository repository) => _repository = repository;

    /// <inheritdoc />
    public Task<PagedResult<Customer>> GetCustomersAsync(QueryOptions options, CancellationToken cancellationToken = default) =>
        _repository.GetPagedAsync(options, cancellationToken);

    /// <inheritdoc />
    public Task<Customer?> GetCustomerAsync(int id, CancellationToken cancellationToken = default) =>
        _repository.GetByIdAsync(id, cancellationToken);

    /// <inheritdoc />
    public async Task<Customer> CreateCustomerAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(customer);

        customer.Email = customer.Email.Trim();
        if (await _repository.EmailExistsAsync(customer.Email, null, cancellationToken))
            throw new InvalidOperationException($"A customer with email '{customer.Email}' already exists.");

        return await _repository.AddAsync(customer, cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateCustomerAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(customer);

        customer.Email = customer.Email.Trim();
        if (await _repository.EmailExistsAsync(customer.Email, customer.Id, cancellationToken))
            throw new InvalidOperationException($"A customer with email '{customer.Email}' already exists.");

        await _repository.UpdateAsync(customer, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteCustomerAsync(int id, CancellationToken cancellationToken = default) =>
        _repository.DeleteAsync(id, cancellationToken);
}
