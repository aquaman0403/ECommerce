using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands.RemoveItemFromCart;

public class RemoveItemFromCartCommand : IRequest<CartDto>
{
    public Guid SkuId { get; set; }
}