using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Queries.GetAvailableCoupons;

public class GetAvailableCouponsQuery : IRequest<List<CouponDto>>
{
    /// <summary>
    /// Giá trị đơn hàng hiện tại (để lọc theo MinOrderAmount)
    /// </summary>
    public decimal? OrderAmount { get; set; }
}