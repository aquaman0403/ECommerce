using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Infrastructure.Services.Payment;

public class PaymentServiceFactory : IPaymentServiceFactory
{
    private readonly IServiceProvider _serviceProvider;

    public PaymentServiceFactory(IServiceProvider serviceProvider)
    {   
        _serviceProvider = serviceProvider;
    }

    public IPaymentService GetService(PaymentProvider provider)
    {
        return provider switch
        {
            PaymentProvider.VnPay => _serviceProvider.GetRequiredKeyedService<IPaymentService>("vnpay"),
            PaymentProvider.Momo => _serviceProvider.GetRequiredKeyedService<IPaymentService>("momo"),
            _ => throw new NotSupportedException($"Payment provider {provider} is not supported")
        };
    }
}