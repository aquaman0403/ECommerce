using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Interfaces;

public interface ICouponService
{
    /// <summary>
    /// Validate và tính discount cho coupon
    /// </summary>
    /// <param name="couponCode">Mã coupon</param>
    /// <param name="orderAmount">Giá trị đơn hàng (subtotal)</param>
    /// <param name="userId">User ID (để kiểm tra private coupon)</param>
    /// <returns>Kết quả validate và số tiền giảm</returns>
    Task<CouponValidationResult> ValidateAndCalculateAsync(string couponCode, decimal orderAmount, Guid userId);
}

public class CouponValidationResult
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
    public decimal DiscountAmount { get; set; }
    public Coupon? Coupon { get; set; }
}
