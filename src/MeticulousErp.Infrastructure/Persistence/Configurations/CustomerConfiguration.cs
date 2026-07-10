using MeticulousErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeticulousErp.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping for <see cref="Customer"/>.</summary>
public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(120);
        builder.Property(c => c.Company).IsRequired().HasMaxLength(120);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(160);
        builder.Property(c => c.Phone).HasMaxLength(40);
        builder.Property(c => c.City).IsRequired().HasMaxLength(80);
        builder.Property(c => c.Country).IsRequired().HasMaxLength(80);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(c => c.Email).IsUnique();
        builder.HasIndex(c => c.Name);

        builder.HasMany(c => c.Orders)
            .WithOne(o => o.Customer)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
