using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands.UpdateCartItem;

public class UpdateCartItemCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    : IRequestHandler<UpdateCartItemCommand, CartDto>
{
    public async Task<CartDto> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
        var sku = await unitOfWork.Skus.GetByIdAsync(request.SkuId);
        if (sku == null || sku.IsDeleted)
            throw new NotFoundException(nameof(Sku), request.SkuId);
        
        var cart = await unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null)
            throw new NotFoundException("Giỏ hàng trống");

        var item = cart.Items.FirstOrDefault(i => i.SkuId == request.SkuId);
        if (item == null)
            throw new NotFoundException("Sản phẩm không có trong giỏ hàng");

        if (request.Quantity > sku.Quantity)
        {
            throw new BadRequestException($"Kho chỉ còn {sku.Quantity} sản phẩm. Không thể cập nhật số lượng lên {request.Quantity}.", ErrorCodes.BadRequest);
        }

        item.Quantity = request.Quantity;
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<CartDto>(cart);
    }
}