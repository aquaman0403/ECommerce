using ECommerce.Application.Features.Payments.Shared;
using MediatR;

namespace ECommerce.Application.Features.Payments.Commands.CreatePayment;

public class CreatePaymentCommand : CreatePaymentRequest, IRequest<CreatePaymentResult>
{
    /// <summary>
    /// IP address của client (được set từ controller)
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;
}

public record CreatePaymentResult(
    Guid OrderId,
    string PaymentUrl,
    string Provider
);