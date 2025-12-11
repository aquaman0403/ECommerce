namespace ECommerce.Application.Common.Settings;

public class GhnSettings
{
    public const string SectionName = "GhnSettings";
    
    /// <summary>
    /// GHN API Base URL
    /// Production: https://online-gateway.ghn.vn
    /// Test: https://dev-online-gateway.ghn.vn
    /// </summary>
    public string BaseUrl { get; set; } = "https://online-gateway.ghn.vn";
    
    /// <summary>
    /// API Token từ GHN
    /// </summary>
    public string Token { get; set; } = string.Empty;
    
    /// <summary>
    /// Shop ID từ GHN
    /// </summary>
    public string ShopId { get; set; } = string.Empty;
    
    /// <summary>
    /// Default Service Type: 2 = E-Commerce Delivery
    /// </summary>
    public int DefaultServiceTypeId { get; set; } = 2;
    
    // ===== Shop Pickup Location =====
    
    /// <summary>
    /// District ID của shop (kho hàng)
    /// </summary>
    public int ShopDistrictId { get; set; }
    
    /// <summary>
    /// Ward Code của shop (kho hàng)
    /// </summary>
    public string ShopWardCode { get; set; } = string.Empty;
}

