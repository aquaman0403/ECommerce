using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Commands.DeleteCoupon;

public class DeleteCouponCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCouponCommand>
{
    public async Task Handle(DeleteCouponCommand request, CancellationToken cancellationToken)
    {
        var coupon = await unitOfWork.Coupons.GetByIdAsync(request.Id);

        if (coupon == null)
            throw new NotFoundException(nameof(Coupon), request.Id);
        
        unitOfWork.Coupons.Delete(coupon);
        await unitOfWork.CompleteAsync(cancellationToken);
    }
}