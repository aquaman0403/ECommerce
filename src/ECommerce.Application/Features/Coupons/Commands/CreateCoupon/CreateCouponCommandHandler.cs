using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Coupons.Commands.CreateCoupon;

public class CreateCouponCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateCouponCommand, CouponDto>
{
    public async Task<CouponDto> Handle(CreateCouponCommand request, CancellationToken cancellationToken)
    {
        var existingCoupon = await unitOfWork.Coupons.GetQueryable()
            .FirstOrDefaultAsync(c => c.Code == request.Code.ToUpper(), cancellationToken);

        if (existingCoupon != null)
            throw new ConflictException($"Mã giảm giá '{request.Code}' đã tồn tại");

        var coupon = mapper.Map<Coupon>(request);
        coupon.Code = request.Code.ToUpper();

        await unitOfWork.Coupons.AddAsync(coupon);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<CouponDto>(coupon);
    }
}