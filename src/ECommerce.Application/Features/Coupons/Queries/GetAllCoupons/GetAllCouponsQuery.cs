using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Queries.GetAllCoupons;

public class GetAllCouponsQuery : IRequest<List<CouponDto>>
{
    public bool? OnlyActive { get; set; } = true;
}