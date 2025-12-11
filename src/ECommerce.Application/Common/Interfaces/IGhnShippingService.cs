namespace ECommerce.Application.Common.Interfaces;

/// <summary>
/// Service tính phí vận chuyển từ GHN
/// </summary>
public interface IGhnShippingService
{
    /// <summary>
    /// Tính phí ship dựa trên địa chỉ và weight
    /// </summary>
    Task<ShippingFeeResult> CalculateFeeAsync(ShippingFeeRequest request);
    
    /// <summary>
    /// Lấy danh sách dịch vụ vận chuyển khả dụng
    /// </summary>
    Task<List<ShippingServiceOption>> GetAvailableServicesAsync(int fromDistrictId, int toDistrictId);
}

/// <summary>
/// Request tính phí ship
/// </summary>
public class ShippingFeeRequest
{
    /// <summary>
    /// Quận/Huyện gửi hàng (Shop)
    /// </summary>
    public int FromDistrictId { get; set; }
    
    /// <summary>
    /// Mã phường gửi hàng (Shop)
    /// </summary>
    public string FromWardCode { get; set; } = string.Empty;
    
    /// <summary>
    /// Quận/Huyện nhận hàng (Khách)
    /// </summary>
    public int ToDistrictId { get; set; }
    
    /// <summary>
    /// Mã phường nhận hàng (Khách)
    /// </summary>
    public string ToWardCode { get; set; } = string.Empty;
    
    /// <summary>
    /// Tổng cân nặng (gram)
    /// </summary>
    public int Weight { get; set; }
    
    /// <summary>
    /// Chiều dài (cm) - optional
    /// </summary>
    public int? Length { get; set; }
    
    /// <summary>
    /// Chiều rộng (cm) - optional
    /// </summary>
    public int? Width { get; set; }
    
    /// <summary>
    /// Chiều cao (cm) - optional
    /// </summary>
    public int? Height { get; set; }
    
    /// <summary>
    /// Giá trị hàng hóa (VND) - để tính bảo hiểm
    /// </summary>
    public int InsuranceValue { get; set; }
    
    /// <summary>
    /// Loại dịch vụ: 2 = E-commerce Delivery (mặc định)
    /// </summary>
    public int ServiceTypeId { get; set; } = 2;
}

/// <summary>
/// Kết quả tính phí ship
/// </summary>
public class ShippingFeeResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// Tổng phí ship (VND)
    /// </summary>
    public int TotalFee { get; set; }
    
    /// <summary>
    /// Phí dịch vụ chính
    /// </summary>
    public int ServiceFee { get; set; }
    
    /// <summary>
    /// Phí bảo hiểm
    /// </summary>
    public int InsuranceFee { get; set; }
    
    /// <summary>
    /// Thời gian giao hàng dự kiến (text)
    /// </summary>
    public string? ExpectedDeliveryTime { get; set; }
}

/// <summary>
/// Dịch vụ vận chuyển khả dụng
/// </summary>
public class ShippingServiceOption
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int ServiceTypeId { get; set; }
}
