using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands.ClearCart;

public class ClearCartCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    : IRequestHandler<ClearCartCommand, CartDto>
{
    public async Task<CartDto> Handle(ClearCartCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var cart = await unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null)
            return new CartDto { Items = [] };

        await unitOfWork.Carts.ClearCartAsync(cart.Id);
        await unitOfWork.CompleteAsync(cancellationToken);
        
        cart.Items.Clear();

        return mapper.Map<CartDto>(cart);
    }
}