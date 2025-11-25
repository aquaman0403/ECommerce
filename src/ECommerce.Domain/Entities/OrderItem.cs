using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Domain.Entities;

public class OrderItem : AuditableEntity<Guid>
{
    public Guid OrderId { get; set; }
    public Guid SkuId { get; set; }
    public Guid Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Required]
    [MaxLength(256)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string SkuCode { get; set; } = string.Empty;

    [MaxLength(512)]
    public string? ImageUrl { get; set; }

    public virtual Order Order { get; set; } = null!;
    public virtual Sku Sku { get; set; } = null!;
}