using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Domain.Entities;

public class Coupon : AuditableEntity<Guid>
{
    [Required]
    [MaxLength(32)]
    public string Code { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    public DiscountType DiscountType { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountValue { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MaxDiscountAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MinOrderAmount { get; set; } = 0;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int UsageLimit { get; set; } = 1;
    public int UsedCount { get; set; } = 0;
    public bool IsActive { get; set; } = false;
    
    public CouponType CouponType { get; set; } = CouponType.Public;
    public virtual ICollection<UserCoupon> UserCoupons { get; set; } = new List<UserCoupon>();
}