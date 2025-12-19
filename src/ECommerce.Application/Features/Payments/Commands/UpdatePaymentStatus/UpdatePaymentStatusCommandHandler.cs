using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Payments.Commands.UpdatePaymentStatus;

public class UpdatePaymentStatusCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePaymentStatusCommand, bool>
{
    public async Task<bool> Handle(UpdatePaymentStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await unitOfWork.Orders.GetOrderWithDetailsAsync(request.OrderId)
                    ?? throw new NotFoundException(nameof(Order), request.OrderId);
        
        // Cập nhật PaymentDetails
        if (order.PaymentDetails != null)
        {
            order.PaymentDetails.TransactionId = request.TransactionId;
            order.PaymentDetails.Status = request.Status;
            order.PaymentDetails.BankCode = request.BankCode;
            order.PaymentDetails.ResponseCode = request.ResponseCode;
            order.PaymentDetails.ResponseMessage = request.ResponseMessage;
            order.PaymentDetails.PaymentTime = DateTime.UtcNow;
        }
        
        // Cập nhật Order status nếu thanh toán thành công
        if (request.Status == PaymentStatus.Completed)
        {
            order.Status = OrderStatus.Processing; // Chuyển sang đang xử lý
        }
        else if (request.Status == PaymentStatus.Failed)
        {
            // Có thể giữ nguyên Pending hoặc tạo status riêng
        }
        
        await unitOfWork.CompleteAsync(cancellationToken);
        return true;
    }
}