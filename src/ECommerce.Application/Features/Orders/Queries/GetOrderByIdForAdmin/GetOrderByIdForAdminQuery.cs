using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetOrderByIdForAdmin;

public class GetOrderByIdForAdminQuery : IRequest<OrderDto>
{
    public Guid OrderId { get; set; }
}
