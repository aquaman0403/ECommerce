using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class UserCoupon : AuditableEntity<Guid>
{
    public Guid UserId { get; set; }
    public Guid CouponId { get; set; }
    
    /// <summary>
    /// Số lần user này đã sử dụng mã (để giới hạn mỗi user chỉ dùng X lần)
    /// </summary>
    public int UsedCount { get; set; } = 0;
    
    /// <summary>
    /// Số lần tối đa user này có thể dùng mã (null = theo UsageLimit của Coupon)
    /// </summary>
    public int? MaxUsagePerUser { get; set; }
    
    public virtual AppUser User { get; set; } = null!;
    public virtual Coupon Coupon { get; set; } = null!;
}