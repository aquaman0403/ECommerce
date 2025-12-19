namespace ECommerce.Application.Common.Interfaces;

/// <summary>
/// Interface cho các payment gateway services (VNPay, MoMo, ZaloPay...)
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Tạo URL thanh toán để redirect user đến cổng thanh toán
    /// </summary>
    /// <param name="orderId">ID đơn hàng</param>
    /// <param name="amount">Số tiền thanh toán (VND)</param>
    /// <param name="orderInfo">Mô tả đơn hàng</param>
    /// <param name="ipAddress">IP của khách hàng</param>
    /// <returns>URL để redirect user</returns>
    Task<string> CreatePaymentUrlAsync(Guid orderId, decimal amount, string orderInfo, string ipAddress);

    /// <summary>
    /// Xử lý IPN callback từ payment gateway (server-to-server)
    /// </summary>
    /// <param name="ipnData">Dữ liệu IPN từ payment gateway</param>
    /// <returns>Kết quả xử lý IPN</returns>
    Task<PaymentIpnResult> ProcessIpnAsync(Dictionary<string, string> ipnData);

    /// <summary>
    /// Xử lý return URL sau khi user thanh toán xong
    /// </summary>
    /// <param name="returnData">Query params từ return URL</param>
    /// <returns>Kết quả thanh toán</returns>
    PaymentReturnResult ProcessReturn(Dictionary<string, string> returnData);
}

/// <summary>
/// Kết quả xử lý IPN callback
/// </summary>
public record PaymentIpnResult(
    bool IsValid, // Signature có hợp lệ không
    Guid OrderId, // ID đơn hàng
    string TransactionId, // Mã giao dịch từ payment gateway
    bool IsSuccess, // Thanh toán thành công không
    string Message, // Thông báo
    string? BankCode = null,
    string? ResponseCode = null
);

/// <summary>
/// Kết quả xử lý Return URL
/// </summary>
public record PaymentReturnResult(
    bool IsValid, // Signature có hợp lệ không
    Guid OrderId, // ID đơn hàng
    bool IsSuccess, // Thanh toán thành công không
    string Message // Thông báo hiển thị cho user
);