using ECommerce.Domain.Enums;

namespace ECommerce.Application.Common.Interfaces;

/// <summary>
/// Factory để lấy payment service theo provider
/// </summary>
public interface IPaymentServiceFactory
{
    IPaymentService GetService(PaymentProvider provider);
}