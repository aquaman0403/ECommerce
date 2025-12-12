using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Interfaces;

/// <summary>
/// Service tính phí ship - dùng chung cho cả Cart và BuyNow
/// </summary>
public interface IShippingCalculator
{
    Task<decimal> CalculateAsync(Address address, int weight, decimal insuranceValue);
}
