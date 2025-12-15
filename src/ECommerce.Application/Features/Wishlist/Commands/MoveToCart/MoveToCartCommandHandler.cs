using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Cart.Commands.AddItemToCart;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Wishlist.Commands.MoveToCart;

public class MoveToCartCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IMediator mediator)
    : IRequestHandler<MoveToCartCommand, CartDto>
{
    public async Task<CartDto> Handle(MoveToCartCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
        
        // Get wishlist item
        var item = await unitOfWork.Wishlist.GetByUserAndProductAsync(userId, request.ProductId)
                   ?? throw new NotFoundException("Sản phẩm không có trong danh sách yêu thích.");
        // Get SKU
        var skuId = request.SkuId;
        if (skuId == null)
        {
            var product = await unitOfWork.Products.GetProductWithDetailsAsync(request.ProductId)
                          ?? throw new NotFoundException(nameof(Product), request.ProductId);

            var firstSku = product.Skus.FirstOrDefault(s => s is { IsDeleted: false, Quantity: > 0 })
                           ?? throw new BadRequestException("Sản phẩm đã hết hàng.");

            skuId = firstSku.Id;
        }

        // Add to cart
        var cart = await mediator.Send(new AddItemToCartCommand
        {
            SkuId = skuId.Value,
            Quantity = request.Quantity
        }, cancellationToken);
        
        // Remove from wishlist
        unitOfWork.Wishlist.Delete(item);
        await unitOfWork.CompleteAsync(cancellationToken);
        
        return cart;
    }
}