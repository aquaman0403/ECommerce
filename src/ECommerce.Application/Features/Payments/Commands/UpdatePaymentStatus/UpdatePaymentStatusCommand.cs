using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Payments.Commands.UpdatePaymentStatus;

public class UpdatePaymentStatusCommand : IRequest<bool>
{
    public Guid OrderId { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
    public string? BankCode { get; set; }
    public string? ResponseCode { get; set; }
    public string? ResponseMessage { get; set; }
}