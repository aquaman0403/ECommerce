namespace ECommerce.Application.Common.Settings;

/// <summary>
/// Cấu hình MoMo Payment Gateway
/// Lấy thông tin từ: https://business.momo.vn/
/// </summary>
public class MomoSettings
{
    public const string SectionName = "MomoSettings";
    
    /// <summary>
    /// Mã đối tác do MoMo cung cấp
    /// </summary>
    public string PartnerCode { get; set; } = string.Empty;
    
    /// <summary>
    /// Access Key do MoMo cung cấp
    /// </summary>
    public string AccessKey { get; set; } = string.Empty;
    
    /// <summary>
    /// Secret Key để tạo chữ ký
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;
    
    /// <summary>
    /// URL của MoMo API
    /// Test: https://test-payment.momo.vn
    /// Production: https://payment.momo.vn
    /// </summary>
    public string BaseUrl { get; set; } = "https://test-payment.momo.vn";
    
    /// <summary>
    /// URL MoMo sẽ redirect user về sau thanh toán
    /// </summary>
    public string ReturnUrl { get; set; } = string.Empty;
    
    /// <summary>
    /// URL MoMo gọi để thông báo kết quả (server-to-server)
    /// </summary>
    public string IpnUrl { get; set; } = string.Empty;
}