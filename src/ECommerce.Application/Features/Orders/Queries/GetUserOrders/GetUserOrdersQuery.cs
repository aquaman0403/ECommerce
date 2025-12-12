using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetUserOrders;

public class GetUserOrdersQuery : IRequest<List<OrderDto>>
{
    
}