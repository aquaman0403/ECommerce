using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Queries.GetCouponById;

public class GetCouponByIdQuery : IRequest<CouponDto>
{
    public Guid Id { get; set; }
}