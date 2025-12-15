using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Wishlist.Commands.AddToWishlist;

public class AddToWishlistCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    : IRequestHandler<AddToWishlistCommand, bool>
{
    public async Task<bool> Handle(AddToWishlistCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var product = await unitOfWork.Products.GetByIdAsync(request.ProductId) ??
                      throw new NotFoundException(nameof(Product), request.ProductId);
        
        if (await unitOfWork.Wishlist.ExistsAsync(userId, request.ProductId))
            return true;

        var item = new WishlistItem
        {
            UserId = userId,
            ProductId = product.Id
        };

        await unitOfWork.Wishlist.AddAsync(item);
        await unitOfWork.CompleteAsync(cancellationToken);

        return true;
    }
}