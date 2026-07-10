using System.ComponentModel.DataAnnotations;
using MeticulousErp.Domain.Common;

namespace MeticulousErp.Domain.Entities;

/// <summary>Represents a sellable product in the catalog.</summary>
public class Product : BaseEntity
{
    /// <summary>Gets or sets the product name.</summary>
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 120 characters.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the stock keeping unit (unique product code).</summary>
    [Required(ErrorMessage = "SKU is required.")]
    [StringLength(40, ErrorMessage = "SKU must not exceed 40 characters.")]
    public string Sku { get; set; } = string.Empty;

    /// <summary>Gets or sets the catalog category.</summary>
    [Required(ErrorMessage = "Category is required.")]
    [StringLength(60, ErrorMessage = "Category must not exceed 60 characters.")]
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets an optional product description.</summary>
    [StringLength(500, ErrorMessage = "Description must not exceed 500 characters.")]
    public string? Description { get; set; }

    /// <summary>Gets or sets the unit price in the store currency.</summary>
    [Range(0.01, 1_000_000, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    /// <summary>Gets or sets the number of units currently in stock.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
    public int StockQuantity { get; set; }

    /// <summary>Gets or sets a value indicating whether the product is available for sale.</summary>
    public bool IsActive { get; set; } = true;
}
