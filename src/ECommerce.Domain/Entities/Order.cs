using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Domain.Entities;

public class Order : AuditableEntity<Guid>
{
    public Guid UserId { get; set; }
    [Required] [MaxLength(32)] public string OrderNumber { get; set; } = string.Empty;
    [Column(TypeName = "decimal(18,2)")] public decimal Subtotal { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal ShippingFee { get; set; }
    [MaxLength(32)] public string? CouponCode { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal CouponDiscountAmount { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal TotalAmount { get; set; }
    [MaxLength(500)] public string? Notes { get; set; }
    [MaxLength(128)] public string? TrackingNumber { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    // ===== Shipping Address (snapshot từ Address) =====
    [Required] [MaxLength(128)] public string ShippingRecipientName { get; set; } = string.Empty;
    [Required] [MaxLength(32)] public string ShippingPhoneNumber { get; set; } = string.Empty;
    [Required] [MaxLength(128)] public string ShippingProvince { get; set; } = string.Empty;
    [MaxLength(128)] public string? ShippingDistrict { get; set; }
    [Required] [MaxLength(128)] public string ShippingWard { get; set; } = string.Empty;
    [Required] [MaxLength(256)] public string ShippingAddressLine { get; set; } = string.Empty;

    // ===== Navigation Properties =====
    public virtual AppUser User { get; set; } = null!;
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual PaymentDetails? PaymentDetails { get; set; }
}