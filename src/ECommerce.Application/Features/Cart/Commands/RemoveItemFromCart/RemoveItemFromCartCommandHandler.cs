using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands.RemoveItemFromCart;

public class RemoveItemFromCartCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    : IRequestHandler<RemoveItemFromCartCommand, CartDto>
{
    public async Task<CartDto> Handle(RemoveItemFromCartCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
        var cart = await unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null)
            throw new NotFoundException("Giỏ hàng trống");
        
        var item = cart.Items.FirstOrDefault(i => i.SkuId == request.SkuId);
        if (item == null) throw new NotFoundException("Sản phẩm không có trong giỏ hàng.");

        // Xóa item
        cart.Items.Remove(item);

        await unitOfWork.CompleteAsync(cancellationToken);
        return mapper.Map<CartDto>(cart);
    }
}