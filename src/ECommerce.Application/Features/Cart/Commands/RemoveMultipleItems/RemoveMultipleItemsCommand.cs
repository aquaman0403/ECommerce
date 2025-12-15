using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands.RemoveMultipleItems;

public class RemoveMultipleItemsCommand : IRequest<CartDto>
{
    public List<Guid> SkuIds { get; set; } = [];
}