using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Domain.Entities;

public class CartItem : AuditableEntity<int>
{
    public int CartId { get; set; }
    public int SkuId { get; set; }
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public virtual Cart Cart { get; set; } = null!;
    public virtual Sku Sku { get; set; } = null!;
}