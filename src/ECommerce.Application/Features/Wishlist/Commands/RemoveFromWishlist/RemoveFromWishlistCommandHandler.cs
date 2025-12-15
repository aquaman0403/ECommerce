using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Wishlist.Commands.RemoveFromWishlist;

public class RemoveFromWishlistCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    : IRequestHandler<RemoveFromWishlistCommand, bool>
{
    public async Task<bool> Handle(RemoveFromWishlistCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
        var item = await unitOfWork.Wishlist.GetByUserAndProductAsync(userId, request.ProductId);
        if (item == null) return true;
        unitOfWork.Wishlist.Delete(item);
        await unitOfWork.CompleteAsync(cancellationToken);
        return true;
    }
}