using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Coupons.Queries.ValidateCoupon;

public class ValidateCouponQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ValidateCouponQuery, CouponValidationResult>
{
    public async Task<CouponValidationResult> Handle(ValidateCouponQuery request, CancellationToken cancellationToken)
    {
        var coupon = await unitOfWork.Coupons.GetQueryable()
            .FirstOrDefaultAsync(c => c.Code == request.Code.ToUpper(), cancellationToken);
        if (coupon == null)
        {
            return new CouponValidationResult
            {
                IsValid = false,
                ErrorMessage = "Mã giảm giá không tồn tại."
            };
        }

        // Kiểm tra trạng thái active
        if (!coupon.IsActive)
        {
            return new CouponValidationResult
            {
                IsValid = false,
                ErrorMessage = "Mã giảm giá đã bị vô hiệu hóa."
            };
        }

        // Kiểm tra thời gian
        var now = DateTime.UtcNow;
        if (now < coupon.StartDate)
        {
            return new CouponValidationResult
            {
                IsValid = false,
                ErrorMessage = $"Mã giảm giá chưa có hiệu lực. Bắt đầu từ {coupon.StartDate:dd/MM/yyyy}."
            };
        }

        if (now > coupon.EndDate)
        {
            return new CouponValidationResult
            {
                IsValid = false,
                ErrorMessage = "Mã giảm giá đã hết hạn."
            };
        }

        // Kiểm tra số lần sử dụng
        if (coupon.UsedCount >= coupon.UsageLimit)
        {
            return new CouponValidationResult
            {
                IsValid = false,
                ErrorMessage = "Mã giảm giá đã hết lượt sử dụng."
            };
        }

        // Kiểm tra giá trị đơn hàng tối thiểu
        if (request.OrderAmount.HasValue && request.OrderAmount.Value < coupon.MinOrderAmount)
        {
            return new CouponValidationResult
            {
                IsValid = false,
                ErrorMessage = $"Đơn hàng tối thiểu {coupon.MinOrderAmount:N0}đ để áp dụng mã này."
            };
        }

        // Tính số tiền giảm
        decimal? discountAmount = null;
        if (request.OrderAmount.HasValue)
        {
            discountAmount = coupon.DiscountType == DiscountType.Percentage
                ? Math.Min(request.OrderAmount.Value * coupon.DiscountValue / 100,
                    coupon.MaxDiscountAmount ?? decimal.MaxValue)
                : Math.Min(coupon.DiscountValue, request.OrderAmount.Value);
        }

        return new CouponValidationResult
        {
            IsValid = true,
            Coupon = mapper.Map<CouponDto>(coupon),
            DiscountAmount = discountAmount
        };
    }
}