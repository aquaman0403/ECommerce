using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetOrderByIdForAdmin;

public class GetOrderByIdForAdminQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetOrderByIdForAdminQuery, OrderDto>
{
    public async Task<OrderDto> Handle(GetOrderByIdForAdminQuery request, CancellationToken cancellationToken)
    {
        var order = await unitOfWork.Orders.GetOrderWithDetailsAsync(request.OrderId)
            ?? throw new NotFoundException(nameof(Order), request.OrderId);

        return mapper.Map<OrderDto>(order);
    }
}
