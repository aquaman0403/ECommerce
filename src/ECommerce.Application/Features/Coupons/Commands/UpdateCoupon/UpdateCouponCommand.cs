using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Coupons.Shared;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Commands.UpdateCoupon;

public class UpdateCouponCommand : CreateUpdateCouponRequest, IRequest<CouponDto>
{
    public Guid Id { get; set; }
}