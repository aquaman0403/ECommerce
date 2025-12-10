using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Queries.ValidateCoupon;

public class ValidateCouponQuery : IRequest<CouponValidationResult>
{
    public string Code { get; set; } = string.Empty;
    public decimal? OrderAmount { get; set; }
}

public class CouponValidationResult
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
    public CouponDto? Coupon { get; set; }
    public decimal? DiscountAmount { get; set; }
}