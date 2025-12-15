using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Wishlist.Queries.GetWishlist;

public class GetWishlistQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    : IRequestHandler<GetWishlistQuery, List<WishlistItemDto>>
{
    public async Task<List<WishlistItemDto>> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập");
        var items = await unitOfWork.Wishlist.GetByUserIdAsync(userId);

        return mapper.Map<List<WishlistItemDto>>(items);
    }
}