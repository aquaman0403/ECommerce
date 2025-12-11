using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Domain.Entities;

public class Sku : AuditableEntity<Guid>
{
    public Guid ProductId { get; set; }

    [Required]
    [MaxLength(128)]
    public string SkuCode { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? SalePrice { get; set; }
    
    /// <summary>
    /// Số lượng tồn kho
    /// </summary>
    public int Quantity { get; set; }
    
    public bool IsDeleted { get; set; }

    [MaxLength(512)]
    public string? ImageUrl { get; set; }

    // ===== Shipping Info =====
    
    /// <summary>
    /// Cân nặng (gram) - dùng để tính phí ship
    /// </summary>
    public int Weight { get; set; } = 200;
    
    /// <summary>
    /// Chiều dài (cm) - optional
    /// </summary>
    public int? Length { get; set; }
    
    /// <summary>
    /// Chiều rộng (cm) - optional
    /// </summary>
    public int? Width { get; set; }
    
    /// <summary>
    /// Chiều cao (cm) - optional
    /// </summary>
    public int? Height { get; set; }

    // ===== Navigation Properties =====
    public virtual Product Product { get; set; } = null!;
    public virtual ICollection<SkuValue> SkuValues { get; set; } = new List<SkuValue>();
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
