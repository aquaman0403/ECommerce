using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetUserOrders;

public class GetUserOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    : IRequestHandler<GetUserOrdersQuery, List<OrderDto>>
{
    public async Task<List<OrderDto>> Handle(GetUserOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Không được đăng nhập");
        var orders = await unitOfWork.Orders.GetOrdersByUserIdAsync(userId);
        return mapper.Map<List<OrderDto>>(orders);
    }
}