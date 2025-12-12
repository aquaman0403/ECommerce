using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Orders.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommand : CreateOrderRequest, IRequest<OrderDto>
{
}