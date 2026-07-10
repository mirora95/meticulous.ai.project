using System.ComponentModel.DataAnnotations;
using MeticulousErp.Domain.Common;

namespace MeticulousErp.Domain.Entities;

/// <summary>Represents a single line on an <see cref="Order"/>.</summary>
public class OrderItem : BaseEntity
{
    /// <summary>Gets or sets the owning order identifier.</summary>
    public int OrderId { get; set; }

    /// <summary>Gets or sets the owning order navigation property.</summary>
    public Order? Order { get; set; }

    /// <summary>Gets or sets the ordered product identifier.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "A product must be selected.")]
    public int ProductId { get; set; }

    /// <summary>Gets or sets the ordered product navigation property.</summary>
    public Product? Product { get; set; }

    /// <summary>Gets or sets the number of units ordered.</summary>
    [Range(1, 10_000, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; } = 1;

    /// <summary>Gets or sets the unit price captured at the time of ordering.</summary>
    [Range(0.01, 1_000_000, ErrorMessage = "Unit price must be greater than 0.")]
    public decimal UnitPrice { get; set; }

    /// <summary>Gets the total price for this line (<see cref="Quantity"/> × <see cref="UnitPrice"/>).</summary>
    public decimal LineTotal => Quantity * UnitPrice;
}
