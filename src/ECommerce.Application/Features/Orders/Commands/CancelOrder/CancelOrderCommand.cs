using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.CancelOrder;

public class CancelOrderCommand : IRequest<OrderDto>
{
    public Guid OrderId { get; set; }
    public string? Reason { get; set; }
}