using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Payments.Commands.CreatePayment;

public class CreatePaymentCommandHandler(
    IUnitOfWork unitOfWork,
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService,
    IPaymentServiceFactory paymentServiceFactory)
    : IRequestHandler<CreatePaymentCommand, CreatePaymentResult>
{
    public async Task<CreatePaymentResult> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
                     ?? throw new UnauthorizedException("Vui lòng đăng nhập");
        
        // Lấy order
        var order = await unitOfWork.Orders.GetOrderWithDetailsAsync(request.OrderId)
                    ?? throw new NotFoundException(nameof(Order), request.OrderId);
        
        // Kiểm tra quyền
        if (order.UserId != userId)
            throw new UnauthorizedException("Không có quyền thanh toán đơn này");
        
        // Kiểm tra trạng thái
        if (order.Status != OrderStatus.Pending)
            throw new BadRequestException("Đơn hàng không ở trạng thái chờ thanh toán");
        
        // Kiểm tra đã có payment chưa
        if (order.PaymentDetails is { Status: PaymentStatus.Completed })
            throw new BadRequestException("Đơn hàng đã được thanh toán");
        
        // Lấy payment service theo provider
        var paymentService = paymentServiceFactory.GetService(request.Provider);

        var orderInfo = $"Thanh toan don hang {order.OrderNumber}";
        var paymentUrl = await paymentService.CreatePaymentUrlAsync(
            request.OrderId,
            order.TotalAmount,
            orderInfo,
            request.IpAddress);
        
        // Tạo hoặc cập nhật PaymentDetails
        if (order.PaymentDetails == null)
        {
            var paymentDetails = new PaymentDetails
            {
                OrderId = order.Id, 
                Amount = order.TotalAmount,
                Provider = request.Provider.ToString(),
                PaymentMethod = request.Provider.ToString(),
                Status = PaymentStatus.Pending
            };
            await dbContext.PaymentDetails.AddAsync(paymentDetails, cancellationToken);
        }
        else
        {
            // Cập nhật provider nếu user chọn phương thức khác
            order.PaymentDetails.Provider = request.Provider.ToString();
            order.PaymentDetails.PaymentMethod = request.Provider.ToString();
        }

        await unitOfWork.CompleteAsync(cancellationToken);
        return new CreatePaymentResult(
            OrderId: order.Id,
            PaymentUrl: paymentUrl,
            Provider: request.Provider.ToString()
        );
    }
}