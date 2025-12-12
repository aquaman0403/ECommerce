using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Orders.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.BuyNow;

public class BuyNowCommand : BuyNowRequest, IRequest<OrderDto>
{
    
}