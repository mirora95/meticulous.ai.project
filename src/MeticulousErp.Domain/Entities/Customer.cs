using System.ComponentModel.DataAnnotations;
using MeticulousErp.Domain.Common;
using MeticulousErp.Domain.Enums;

namespace MeticulousErp.Domain.Entities;

/// <summary>Represents a customer that places orders.</summary>
public class Customer : BaseEntity
{
    /// <summary>Gets or sets the customer's full contact name.</summary>
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 120 characters.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the company the customer belongs to.</summary>
    [Required(ErrorMessage = "Company is required.")]
    [StringLength(120, ErrorMessage = "Company must not exceed 120 characters.")]
    public string Company { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer's email address.</summary>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    [StringLength(160, ErrorMessage = "Email must not exceed 160 characters.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer's phone number.</summary>
    [Phone(ErrorMessage = "A valid phone number is required.")]
    [StringLength(40, ErrorMessage = "Phone must not exceed 40 characters.")]
    public string? Phone { get; set; }

    /// <summary>Gets or sets the city in which the customer is located.</summary>
    [Required(ErrorMessage = "City is required.")]
    [StringLength(80, ErrorMessage = "City must not exceed 80 characters.")]
    public string City { get; set; } = string.Empty;

    /// <summary>Gets or sets the country in which the customer is located.</summary>
    [Required(ErrorMessage = "Country is required.")]
    [StringLength(80, ErrorMessage = "Country must not exceed 80 characters.")]
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer's lifecycle status.</summary>
    public CustomerStatus Status { get; set; } = CustomerStatus.Prospect;

    /// <summary>Gets the orders placed by this customer.</summary>
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
