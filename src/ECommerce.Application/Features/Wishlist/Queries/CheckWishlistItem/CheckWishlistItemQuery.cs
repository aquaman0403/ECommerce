using MediatR;

namespace ECommerce.Application.Features.Wishlist.Queries.CheckWishlistItem;

public class CheckWishlistItemQuery : IRequest<bool>
{
    public Guid ProductId { get; set; }
}