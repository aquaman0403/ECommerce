using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands.RemoveMultipleItems;

public class RemoveMultipleItemsCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ICurrentUserService currentUserService)
    : IRequestHandler<RemoveMultipleItemsCommand, CartDto>
{
    public async Task<CartDto> Handle(RemoveMultipleItemsCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        if (request.SkuIds.Count == 0)
            throw new BadRequestException("Vui lòng chọn sản phẩm cần xóa.");

        var cart = await unitOfWork.Carts.GetCartByUserIdAsync(userId)
                   ?? throw new BadRequestException("Giỏ hàng trống.");

        await unitOfWork.Carts.RemoveItemsBySkuIdsAsync(cart.Id, request.SkuIds);
        await unitOfWork.CompleteAsync(cancellationToken);

        cart = await unitOfWork.Carts.GetCartByUserIdAsync(userId);
        return mapper.Map<CartDto>(cart ?? new Domain.Entities.Cart());
    }
}