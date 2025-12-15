using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Wishlist.Queries.GetWishlist;

public class GetWishlistQuery : IRequest<List<WishlistItemDto>>
{
    
}