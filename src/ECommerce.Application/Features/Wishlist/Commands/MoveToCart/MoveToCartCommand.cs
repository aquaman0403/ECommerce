using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Wishlist.Commands.MoveToCart;

public class MoveToCartCommand : IRequest<CartDto>
{
    public Guid ProductId { get; set; }
    public Guid? SkuId { get; set; } // Optional, nếu không có thì lấy SKU đầu tiên
    public int Quantity { get; set; } = 1;
}