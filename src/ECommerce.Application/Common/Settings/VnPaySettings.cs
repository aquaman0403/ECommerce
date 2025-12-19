namespace ECommerce.Application.Common.Settings;

/// <summary>
/// Cấu hình VNPay Payment Gateway
/// Lấy thông tin từ: https://sandbox.vnpayment.vn/merchantv2/
/// </summary>
public class VnPaySettings
{
    public const string SectionName = "VnPaySettings";

    /// <summary>
    /// Mã website của merchant trên hệ thống của VNPAY
    /// </summary>
    public string TmnCode { get; set; } = string.Empty;

    /// <summary>
    /// Chuỗi bí mật dùng để tạo checksum
    /// </summary>
    public string HashSecret { get; set; } = string.Empty;

    /// <summary>
    /// URL của VNPAY (sandbox hoặc production)
    /// Sandbox: https://sandbox.vnpayment.vn/paymentv2/vpcpay.html
    /// Production: https://pay.vnpay.vn/vpcpay.html
    /// </summary>
    public string BaseUrl { get; set; } = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";

    /// <summary>
    /// Phiên bản API (hiện tại là 2.1.0)
    /// </summary>
    public string Version { get; set; } = "2.1.0";

    /// <summary>
    /// URL VNPay sẽ redirect user về sau thanh toán
    /// Ví dụ: https://yourdomain.com/api/payments/vnpay-return
    /// </summary>
    public string ReturnUrl { get; set; } = string.Empty;
}