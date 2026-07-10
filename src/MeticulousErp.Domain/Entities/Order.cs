using System.ComponentModel.DataAnnotations;
using MeticulousErp.Domain.Common;
using MeticulousErp.Domain.Enums;

namespace MeticulousErp.Domain.Entities;

/// <summary>Represents a sales order placed by a <see cref="Entities.Customer"/>.</summary>
public class Order : BaseEntity
{
    /// <summary>Gets or sets the human-readable order number (e.g. <c>ORD-00123</c>).</summary>
    [Required]
    [StringLength(20)]
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the customer that placed the order.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "A customer must be selected.")]
    public int CustomerId { get; set; }

    /// <summary>Gets or sets the customer navigation property.</summary>
    public Customer? Customer { get; set; }

    /// <summary>Gets or sets the date the order was placed.</summary>
    public DateTime OrderDate { get; set; }

    /// <summary>Gets or sets the fulfilment status of the order.</summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>Gets or sets the line items that make up the order.</summary>
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    /// <summary>Gets the total monetary value of the order across all line items.</summary>
    public decimal TotalAmount => Items?.Sum(i => i.LineTotal) ?? 0m;

    /// <summary>Gets the total number of units across all line items.</summary>
    public int TotalItems => Items?.Sum(i => i.Quantity) ?? 0;
}
