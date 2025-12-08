using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands.AddItemToCart;

public class AddItemToCartCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    : IRequestHandler<AddItemToCartCommand, CartDto>
{
    public async Task<CartDto> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var sku = await unitOfWork.Skus.GetByIdAsync(request.SkuId);
        if (sku == null || sku.IsDeleted)
        {
            throw new NotFoundException(nameof(Sku), request.SkuId);
        }
        
        var cart = await unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Domain.Entities.Cart { UserId = userId };
            await unitOfWork.Carts.AddAsync(cart);
        }
        
        var existingItem = cart.Items.FirstOrDefault(i => i.SkuId == request.SkuId);

        var newQuantity = request.Quantity;
        
        if (existingItem != null)
        {
            newQuantity += existingItem.Quantity;
        }

        if (newQuantity > sku.Quantity)
        {
            throw new BadRequestException($"Sản phẩm này chỉ còn lại {sku.Quantity} cái trong kho.", ErrorCodes.BadRequest);
        }

        if (existingItem != null)
        {
            existingItem.Quantity = newQuantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                SkuId = request.SkuId,
                Quantity = request.Quantity
            });
        }

        await unitOfWork.CompleteAsync(cancellationToken);
        
        var updatedCart = await unitOfWork.Carts.GetCartByUserIdAsync(userId);
        return mapper.Map<CartDto>(updatedCart);
    }
}