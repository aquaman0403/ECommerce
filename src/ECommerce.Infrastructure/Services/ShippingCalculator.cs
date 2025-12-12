using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Settings;
using ECommerce.Domain.Entities;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services;

public class ShippingCalculator(
    IGhnShippingService ghnShippingService,
    IOptions<GhnSettings> ghnSettings) : IShippingCalculator
{
    private readonly GhnSettings _settings = ghnSettings.Value;

    public async Task<decimal> CalculateAsync(Address address, int weight, decimal insuranceValue)
    {
        if (address.GhnDistrictId == null || string.IsNullOrEmpty(address.GhnWardCode))
            throw new BadRequestException("Địa chỉ chưa có thông tin vận chuyển GHN.");

        var request = new ShippingFeeRequest
        {
            FromDistrictId = _settings.ShopDistrictId,
            FromWardCode = _settings.ShopWardCode,
            ToDistrictId = address.GhnDistrictId.Value,
            ToWardCode = address.GhnWardCode,
            Weight = weight > 0 ? weight : 200,
            InsuranceValue = (int)insuranceValue,
            ServiceTypeId = _settings.DefaultServiceTypeId
        };

        var result = await ghnShippingService.CalculateFeeAsync(request);

        return !result.Success
            ? throw new BadRequestException($"Không thể tính phí ship: {result.ErrorMessage}")
            : result.TotalFee;
    }
}
