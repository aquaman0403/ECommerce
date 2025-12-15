using MediatR;

namespace ECommerce.Application.Features.Wishlist.Commands.RemoveFromWishlist;

public class RemoveFromWishlistCommand : IRequest<bool>
{
    public Guid ProductId { get; set; }
}