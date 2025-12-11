using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services.Shipping;

public class GhnShippingService : IGhnShippingService
{
    private readonly HttpClient _httpClient;
    private readonly GhnSettings _settings;
    private readonly ILogger<GhnShippingService> _logger;

    public GhnShippingService(
        HttpClient httpClient,
        IOptions<GhnSettings> settings,
        ILogger<GhnShippingService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;

        _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
        _httpClient.DefaultRequestHeaders.Add("Token", _settings.Token);
        _httpClient.DefaultRequestHeaders.Add("ShopId", _settings.ShopId);
    }

    public async Task<ShippingFeeResult> CalculateFeeAsync(ShippingFeeRequest request)
    {
        try
        {
            var ghnRequest = new
            {
                service_type_id = request.ServiceTypeId,
                from_district_id = request.FromDistrictId,
                from_ward_code = request.FromWardCode,
                to_district_id = request.ToDistrictId,
                to_ward_code = request.ToWardCode,
                weight = request.Weight,
                length = request.Length ?? 20,
                width = request.Width ?? 15,
                height = request.Height ?? 10,
                insurance_value = request.InsuranceValue
            };

            var response = await _httpClient.PostAsJsonAsync(
                "/shiip/public-api/v2/shipping-order/fee", ghnRequest);

            var result = await response.Content.ReadFromJsonAsync<GhnFeeResponse>();

            if (result?.Code == 200 && result.Data != null)
            {
                return new ShippingFeeResult
                {
                    Success = true,
                    TotalFee = result.Data.Total,
                    ServiceFee = result.Data.ServiceFee,
                    InsuranceFee = result.Data.InsuranceFee
                };
            }

            _logger.LogWarning("GHN CalculateFee failed: {Code} - {Message}", 
                result?.Code, result?.Message);
            
            return new ShippingFeeResult
            {
                Success = false,
                ErrorMessage = result?.Message ?? "Không thể tính phí vận chuyển"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating shipping fee");
            return new ShippingFeeResult
            {
                Success = false,
                ErrorMessage = "Lỗi kết nối đến dịch vụ vận chuyển"
            };
        }
    }

    public async Task<List<ShippingServiceOption>> GetAvailableServicesAsync(
        int fromDistrictId, int toDistrictId)
    {
        try
        {
            var request = new
            {
                shop_id = int.Parse(_settings.ShopId),
                from_district = fromDistrictId,
                to_district = toDistrictId
            };

            var response = await _httpClient.PostAsJsonAsync(
                "/shiip/public-api/v2/shipping-order/available-services", request);

            var result = await response.Content.ReadFromJsonAsync<GhnServicesResponse>();

            if (result?.Code == 200 && result.Data != null)
            {
                return result.Data.Select(s => new ShippingServiceOption
                {
                    ServiceId = s.ServiceId,
                    ServiceName = s.ShortName,
                    ServiceTypeId = s.ServiceTypeId
                }).ToList();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching available services");
        }

        return [];
    }
}

#region GHN API Response Models

internal class GhnFeeResponse
{
    [JsonPropertyName("code")]
    public int Code { get; set; }
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
    
    [JsonPropertyName("data")]
    public GhnFeeData? Data { get; set; }
}

internal class GhnFeeData
{
    [JsonPropertyName("total")]
    public int Total { get; set; }
    
    [JsonPropertyName("service_fee")]
    public int ServiceFee { get; set; }
    
    [JsonPropertyName("insurance_fee")]
    public int InsuranceFee { get; set; }
}

internal class GhnServicesResponse
{
    [JsonPropertyName("code")]
    public int Code { get; set; }
    
    [JsonPropertyName("data")]
    public List<GhnServiceData>? Data { get; set; }
}

internal class GhnServiceData
{
    [JsonPropertyName("service_id")]
    public int ServiceId { get; set; }
    
    [JsonPropertyName("short_name")]
    public string ShortName { get; set; } = string.Empty;
    
    [JsonPropertyName("service_type_id")]
    public int ServiceTypeId { get; set; }
}

#endregion
