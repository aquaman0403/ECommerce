using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class Cart : AuditableEntity<Guid>
{
    public Guid? UserId { get; set; }

    [MaxLength(256)]
    public string? SessionId { get; set; }

    [MaxLength(32)]
    public string? CouponCode { get; set; }
    public Guid? CouponId { get; set; }

    public virtual AppUser? User { get; set; }
    public virtual Coupon? Coupon { get; set; }
    public virtual ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}