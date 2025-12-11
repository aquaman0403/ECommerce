using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Settings;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services.Shipping;

public class GhnLocationService : IGhnLocationService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<GhnLocationService> _logger;

    private const string ProvinceCacheKey = "GHN_Provinces";
    private const string DistrictCacheKeyPrefix = "GHN_Districts_";
    private const string WardCacheKeyPrefix = "GHN_Wards_";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

    public GhnLocationService(
        HttpClient httpClient,
        IMemoryCache cache,
        IOptions<GhnSettings> settings,
        ILogger<GhnLocationService> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _logger = logger;

        var ghnSettings = settings.Value;
        _httpClient.BaseAddress = new Uri(ghnSettings.BaseUrl);
        _httpClient.DefaultRequestHeaders.Add("Token", ghnSettings.Token);
    }

    public async Task<List<GhnProvince>> GetProvincesAsync()
    {
        if (_cache.TryGetValue(ProvinceCacheKey, out List<GhnProvince>? cached) && cached != null)
            return cached;

        try
        {
            var response = await _httpClient.GetFromJsonAsync<GhnApiResponse<List<GhnProvinceResponse>>>(
                "/shiip/public-api/master-data/province");

            if (response?.Code == 200 && response.Data != null)
            {
                var provinces = response.Data
                    .OrderBy(p => p.ProvinceName)
                    .Select(p => new GhnProvince
                    {
                        ProvinceId = p.ProvinceID,
                        ProvinceName = p.ProvinceName,
                        NameExtension = p.NameExtension ?? []
                    }).ToList();

                _cache.Set(ProvinceCacheKey, provinces, CacheDuration);
                return provinces;
            }

            _logger.LogWarning("GHN GetProvinces returned code: {Code}, message: {Message}", 
                response?.Code, response?.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching GHN provinces");
        }

        return [];
    }

    public async Task<List<GhnDistrict>> GetDistrictsAsync(int provinceId)
    {
        var cacheKey = $"{DistrictCacheKeyPrefix}{provinceId}";
        
        if (_cache.TryGetValue(cacheKey, out List<GhnDistrict>? cached) && cached != null)
            return cached;

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/shiip/public-api/master-data/district",
                new { province_id = provinceId });

            var result = await response.Content.ReadFromJsonAsync<GhnApiResponse<List<GhnDistrictResponse>>>();

            if (result?.Code == 200 && result.Data != null)
            {
                var districts = result.Data
                    .OrderBy(d => d.DistrictName)
                    .Select(d => new GhnDistrict
                    {
                        DistrictId = d.DistrictID,
                        ProvinceId = d.ProvinceID,
                        DistrictName = d.DistrictName,
                        NameExtension = d.NameExtension ?? []
                    }).ToList();

                _cache.Set(cacheKey, districts, CacheDuration);
                return districts;
            }

            _logger.LogWarning("GHN GetDistricts for province {ProvinceId} returned code: {Code}", 
                provinceId, result?.Code);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching GHN districts for province {ProvinceId}", provinceId);
        }

        return [];
    }

    public async Task<List<GhnWard>> GetWardsAsync(int districtId)
    {
        var cacheKey = $"{WardCacheKeyPrefix}{districtId}";
        
        if (_cache.TryGetValue(cacheKey, out List<GhnWard>? cached) && cached != null)
            return cached;

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/shiip/public-api/master-data/ward",
                new { district_id = districtId });

            var result = await response.Content.ReadFromJsonAsync<GhnApiResponse<List<GhnWardResponse>>>();

            if (result?.Code == 200 && result.Data != null)
            {
                var wards = result.Data
                    .OrderBy(w => w.WardName)
                    .Select(w => new GhnWard
                    {
                        WardCode = w.WardCode,
                        DistrictId = w.DistrictID,
                        WardName = w.WardName,
                        NameExtension = w.NameExtension ?? []
                    }).ToList();

                _cache.Set(cacheKey, wards, CacheDuration);
                return wards;
            }

            _logger.LogWarning("GHN GetWards for district {DistrictId} returned code: {Code}", 
                districtId, result?.Code);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching GHN wards for district {DistrictId}", districtId);
        }

        return [];
    }
}

#region GHN API Response Models

internal class GhnApiResponse<T>
{
    [JsonPropertyName("code")]
    public int Code { get; set; }
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
    
    [JsonPropertyName("data")]
    public T? Data { get; set; }
}

internal class GhnProvinceResponse
{
    [JsonPropertyName("ProvinceID")]
    public int ProvinceID { get; set; }
    
    [JsonPropertyName("ProvinceName")]
    public string ProvinceName { get; set; } = string.Empty;
    
    [JsonPropertyName("NameExtension")]
    public string[]? NameExtension { get; set; }
}

internal class GhnDistrictResponse
{
    [JsonPropertyName("DistrictID")]
    public int DistrictID { get; set; }
    
    [JsonPropertyName("ProvinceID")]
    public int ProvinceID { get; set; }
    
    [JsonPropertyName("DistrictName")]
    public string DistrictName { get; set; } = string.Empty;
    
    [JsonPropertyName("NameExtension")]
    public string[]? NameExtension { get; set; }
}

internal class GhnWardResponse
{
    [JsonPropertyName("WardCode")]
    public string WardCode { get; set; } = string.Empty;
    
    [JsonPropertyName("DistrictID")]
    public int DistrictID { get; set; }
    
    [JsonPropertyName("WardName")]
    public string WardName { get; set; } = string.Empty;
    
    [JsonPropertyName("NameExtension")]
    public string[]? NameExtension { get; set; }
}

#endregion
