using MeticulousErp.Domain.Common;
using MeticulousErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeticulousErp.Infrastructure.Persistence;

/// <summary>Entity Framework Core database context for the ERP demo.</summary>
public class AppDbContext : DbContext
{
    /// <summary>Initializes a new instance of the <see cref="AppDbContext"/> class.</summary>
    /// <param name="options">The context configuration options.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>Gets the customers set.</summary>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>Gets the products set.</summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>Gets the orders set.</summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>Gets the order items set.</summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    /// <inheritdoc />
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public override int SaveChanges()
    {
        ApplyAuditTimestamps();
        return base.SaveChanges();
    }

    private void ApplyAuditTimestamps()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAtUtc = now;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAtUtc = now;
                    break;
            }
        }
    }
}
