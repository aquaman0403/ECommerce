using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;

public class UpdateOrderStatusCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateOrderStatusCommand, OrderDto>
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> ValidTransitions = new()
    {
        { OrderStatus.Pending, [OrderStatus.Processing, OrderStatus.Cancelled] },
        { OrderStatus.Processing, [OrderStatus.Shipped, OrderStatus.Cancelled] },
        { OrderStatus.Shipped, [OrderStatus.Delivered] },
        { OrderStatus.Delivered, [] },
        { OrderStatus.Cancelled, [] }
    };
    
    public async Task<OrderDto> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await unitOfWork.Orders.GetOrderWithDetailsAsync(request.OrderId)
                    ?? throw new NotFoundException(nameof(Order), request.OrderId);
        
        if (!ValidTransitions[order.Status].Contains(request.NewStatus))
            throw new BadRequestException($"Không thể chuyển từ {order.Status} sang {request.NewStatus}.");
        
        // Hoàn kho nếu hủy
        if (request.NewStatus == OrderStatus.Cancelled)
        {
            foreach (var item in order.OrderItems)
            {
                var sku = await unitOfWork.Skus.GetByIdAsync(item.SkuId);
                if (sku == null) continue;
                sku.Quantity += item.Quantity;
                unitOfWork.Skus.Update(sku);
            }
        }
        order.Status = request.NewStatus;
        
        if (!string.IsNullOrEmpty(request.TrackingNumber))
            order.TrackingNumber = request.TrackingNumber;
        
        unitOfWork.Orders.Update(order);
        await unitOfWork.CompleteAsync(cancellationToken);
        
        return mapper.Map<OrderDto>(order);
    }
}