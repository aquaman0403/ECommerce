using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class Address : AuditableEntity<int>
{
    public Guid UserId { get; set; }

    [Required]
    [MaxLength(128)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string RecipientName { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string AddressLine1 { get; set; } = string.Empty;

    [MaxLength(256)]
    public string? AddressLine2 { get; set; }

    [Required]
    [MaxLength(128)]
    public string Country { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string State { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string PhoneNumber { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public virtual AppUser User { get; set; } = null!;
}