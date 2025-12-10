using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Coupons.Commands.UpdateCoupon;

public class UpdateCouponCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateCouponCommand, CouponDto>
{
    public async Task<CouponDto> Handle(UpdateCouponCommand request, CancellationToken cancellationToken)
    {
        var coupon = await unitOfWork.Coupons.GetByIdAsync(request.Id);
        if (coupon == null)
            throw new NotFoundException(nameof(Coupon), request.Id);
        
        // Kiểm tra mã mới có bị trùng lặp không (nếu có thay đổi)
        if (request.Code.ToUpper() != request.Code)
        {
            var exitingCoupon = await unitOfWork.Coupons.GetQueryable()
                .FirstOrDefaultAsync(c => c.Code == request.Code.ToUpper(), cancellationToken);
            
            if (exitingCoupon != null)
                throw new ConflictException($"Mã giảm giá '{request.Code}' đã tồn tại");
        }
        
        coupon.Code = request.Code.ToUpper();
        coupon.Description = request.Description;
        coupon.DiscountType = request.DiscountType;
        coupon.DiscountValue = request.DiscountValue;
        coupon.MaxDiscountAmount = request.MaxDiscountAmount;
        coupon.MinOrderAmount = request.MinOrderAmount;
        coupon.StartDate = request.StartDate;
        coupon.EndDate = request.EndDate;
        coupon.UsageLimit = request.UsageLimit;
        coupon.IsActive = request.IsActive;

        unitOfWork.Coupons.Update(coupon);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<CouponDto>(coupon);
    }
}