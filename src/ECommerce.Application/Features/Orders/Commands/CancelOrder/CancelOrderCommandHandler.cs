using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.CancelOrder;

public class CancelOrderCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    : IRequestHandler<CancelOrderCommand, OrderDto>
{
    public async Task<OrderDto> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập");
        var order = await unitOfWork.Orders.GetOrderWithDetailsAsync(request.OrderId)
                    ?? throw new NotFoundException(nameof(Order), request.OrderId);

        if (order.UserId != userId)
            throw new UnauthorizedException("Không có quyền.");

        if (order.Status != OrderStatus.Pending)
            throw new BadRequestException("Chỉ huỷ được đơn hàng đang chờ xử lý");

        foreach (var item in order.OrderItems)
        {
            var sku = await unitOfWork.Skus.GetByIdAsync(item.SkuId);
            if (sku == null) continue;
            sku.Quantity += item.Quantity;
            unitOfWork.Skus.Update(sku);
        }

        order.Status = OrderStatus.Cancelled;
        if (!string.IsNullOrEmpty(request.Reason))
            order.Notes = $"{order.Notes}\n[Lý do hủy]: {request.Reason}";
        
        unitOfWork.Orders.Update(order);
        
        await unitOfWork.CompleteAsync(cancellationToken);
        return mapper.Map<OrderDto>(order);
    }
}