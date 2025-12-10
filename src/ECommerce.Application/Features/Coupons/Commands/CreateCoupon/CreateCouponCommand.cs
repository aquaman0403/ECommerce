using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Coupons.Shared;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Commands.CreateCoupon;

public class CreateCouponCommand : CreateUpdateCouponRequest, IRequest<CouponDto>
{
    
}