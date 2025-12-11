namespace ECommerce.Application.Common.Interfaces;

/// <summary>
/// Service để lấy dữ liệu địa giới hành chính từ GHN
/// </summary>
public interface IGhnLocationService
{
    Task<List<GhnProvince>> GetProvincesAsync();
    Task<List<GhnDistrict>> GetDistrictsAsync(int provinceId);
    Task<List<GhnWard>> GetWardsAsync(int districtId);
}

/// <summary>
/// Tỉnh/Thành phố từ GHN
/// </summary>
public class GhnProvince
{
    public int ProvinceId { get; set; }
    public string ProvinceName { get; set; } = string.Empty;
    public string[] NameExtension { get; set; } = [];
}

/// <summary>
/// Quận/Huyện từ GHN (legacy - vẫn cần để tính phí ship)
/// </summary>
public class GhnDistrict
{
    public int DistrictId { get; set; }
    public int ProvinceId { get; set; }
    public string DistrictName { get; set; } = string.Empty;
    public string[] NameExtension { get; set; } = [];
}

/// <summary>
/// Phường/Xã từ GHN
/// </summary>
public class GhnWard
{
    public string WardCode { get; set; } = string.Empty;
    public int DistrictId { get; set; }
    public string WardName { get; set; } = string.Empty;
    public string[] NameExtension { get; set; } = [];
}
