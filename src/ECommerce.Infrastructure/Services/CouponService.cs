using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class CouponService(IUnitOfWork unitOfWork) : ICouponService
{
    public async Task<CouponValidationResult> ValidateAndCalculateAsync(string couponCode, decimal orderAmount, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
            return Fail("Mã giảm giá không được để trống.");

        // Single query với Include UserCoupons
        var coupon = await unitOfWork.Coupons.GetQueryable()
            .Include(c => c.UserCoupons.Where(uc => uc.UserId == userId))
            .FirstOrDefaultAsync(c => c.Code == couponCode.ToUpper());

        if (coupon == null)
            return Fail("Mã giảm giá không tồn tại.");

        if (!coupon.IsActive)
            return Fail("Mã giảm giá đã bị vô hiệu hóa.");

        var now = DateTime.UtcNow;
        if (now < coupon.StartDate)
            return Fail($"Mã giảm giá chưa có hiệu lực. Bắt đầu từ {coupon.StartDate:dd/MM/yyyy}.");

        if (now > coupon.EndDate)
            return Fail("Mã giảm giá đã hết hạn.");

        if (coupon.UsedCount >= coupon.UsageLimit)
            return Fail("Mã giảm giá đã hết lượt sử dụng.");

        if (orderAmount < coupon.MinOrderAmount)
            return Fail($"Đơn hàng tối thiểu {coupon.MinOrderAmount:N0}đ để áp dụng mã này.");

        // Kiểm tra UserSpecific coupon
        if (coupon.CouponType == CouponType.UserSpecific)
        {
            var userCoupon = coupon.UserCoupons.FirstOrDefault();
            if (userCoupon == null)
                return Fail("Mã giảm giá này không dành cho bạn.");

            var maxUsage = userCoupon.MaxUsagePerUser ?? 1;
            if (userCoupon.UsedCount >= maxUsage)
                return Fail("Bạn đã sử dụng hết lượt của mã giảm giá này.");
        }

        // Tính discount
        var discountAmount = coupon.DiscountType == DiscountType.Percentage
            ? Math.Min(orderAmount * coupon.DiscountValue / 100, coupon.MaxDiscountAmount ?? decimal.MaxValue)
            : Math.Min(coupon.DiscountValue, orderAmount);

        return new CouponValidationResult
        {
            IsValid = true,
            DiscountAmount = discountAmount,
            Coupon = coupon
        };
    }

    private static CouponValidationResult Fail(string message) => new()
    {
        IsValid = false,
        ErrorMessage = message
    };
}
