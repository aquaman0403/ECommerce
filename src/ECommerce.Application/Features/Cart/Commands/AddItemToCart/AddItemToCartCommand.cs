using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands.AddItemToCart;

public class AddItemToCartCommand : IRequest<CartDto>
{
    [Required] public Guid SkuId { get; set; }
    public int Quantity { get; set; } = 1;
}