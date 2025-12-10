using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Queries.GetCouponById;

public class GetCouponByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetCouponByIdQuery, CouponDto>
{
    public async Task<CouponDto> Handle(GetCouponByIdQuery request, CancellationToken cancellationToken)
    {
        var coupon = await unitOfWork.Coupons.GetByIdAsync(request.Id);

        return coupon == null
            ? throw new NotFoundException(nameof(Coupon), request.Id)
            : mapper.Map<CouponDto>(coupon);
    }
}