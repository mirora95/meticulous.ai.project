using MeticulousErp.Application.Common;
using MeticulousErp.Application.Services;
using MeticulousErp.Domain.Entities;
using MeticulousErp.Domain.Enums;
using MeticulousErp.Infrastructure.Persistence.Repositories;

namespace MeticulousErp.Tests;

/// <summary>Tests for <see cref="CustomerService"/> covering CRUD, uniqueness and search.</summary>
public sealed class CustomerServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    private CustomerService CreateService(out CustomerRepository repository)
    {
        repository = new CustomerRepository(_db.CreateContext());
        return new CustomerService(repository);
    }

    private static Customer NewCustomer(string name = "Jane Doe", string email = "jane@example.com") => new()
    {
        Name = name,
        Company = "Acme",
        Email = email,
        City = "Metropolis",
        Country = "United States",
        Status = CustomerStatus.Active
    };

    [Fact]
    public async Task CreateCustomerAsync_PersistsAndAssignsId()
    {
        var service = CreateService(out _);

        var created = await service.CreateCustomerAsync(NewCustomer());

        Assert.True(created.Id > 0);
        Assert.True(created.CreatedAtUtc > DateTime.MinValue);
    }

    [Fact]
    public async Task CreateCustomerAsync_DuplicateEmail_Throws()
    {
        var service = CreateService(out _);
        await service.CreateCustomerAsync(NewCustomer(email: "dup@example.com"));

        var duplicate = NewCustomer(name: "Other", email: "dup@example.com");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateCustomerAsync(duplicate));
    }

    [Fact]
    public async Task UpdateCustomerAsync_ChangingToExistingEmail_Throws()
    {
        var service = CreateService(out _);
        await service.CreateCustomerAsync(NewCustomer(name: "A", email: "a@example.com"));
        var second = await service.CreateCustomerAsync(NewCustomer(name: "B", email: "b@example.com"));

        second.Email = "a@example.com";

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateCustomerAsync(second));
    }

    [Fact]
    public async Task GetCustomersAsync_Search_FiltersByCompany()
    {
        var service = CreateService(out _);
        await service.CreateCustomerAsync(NewCustomer(name: "One", email: "one@example.com"));
        var special = NewCustomer(name: "Two", email: "two@example.com");
        special.Company = "Globex Corporation";
        await service.CreateCustomerAsync(special);

        var result = await service.GetCustomersAsync(new QueryOptions { Search = "Globex" });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Two", result.Items[0].Name);
    }

    [Fact]
    public async Task GetCustomersAsync_Paginates()
    {
        var service = CreateService(out _);
        for (var i = 0; i < 15; i++)
            await service.CreateCustomerAsync(NewCustomer(name: $"Customer {i:D2}", email: $"c{i}@example.com"));

        var page2 = await service.GetCustomersAsync(new QueryOptions { Page = 2, PageSize = 10 });

        Assert.Equal(15, page2.TotalCount);
        Assert.Equal(5, page2.Items.Count);
        Assert.Equal(2, page2.TotalPages);
    }

    [Fact]
    public async Task DeleteCustomerAsync_RemovesCustomer()
    {
        var service = CreateService(out _);
        var created = await service.CreateCustomerAsync(NewCustomer());

        var deleted = await service.DeleteCustomerAsync(created.Id);

        Assert.True(deleted);
        Assert.Null(await service.GetCustomerAsync(created.Id));
    }

    public void Dispose() => _db.Dispose();
}
