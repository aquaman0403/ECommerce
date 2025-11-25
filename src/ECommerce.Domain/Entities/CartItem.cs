using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Domain.Entities;

public class CartItem : AuditableEntity<Guid>
{
    public Guid CartId { get; set; }
    public Guid SkuId { get; set; }
    public Guid Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public virtual Cart Cart { get; set; } = null!;
    public virtual Sku Sku { get; set; } = null!;
}