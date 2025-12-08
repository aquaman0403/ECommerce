using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands.UpdateCartItem;

public class UpdateCartItemCommand : IRequest<CartDto>
{
    [Required] public Guid SkuId { get; set; }
    public int Quantity { get; set; }
}