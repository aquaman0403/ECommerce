using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Wishlist.Queries.CheckWishlistItem;

public class CheckWishlistItemQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    : IRequestHandler<CheckWishlistItemQuery, bool>
{
    public async Task<bool> Handle(CheckWishlistItemQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
        return await unitOfWork.Wishlist.ExistsAsync(userId, request.ProductId);
    }
}