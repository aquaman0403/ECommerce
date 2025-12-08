namespace ECommerce.Application.Common.Models;

/// <summary>
/// Kết quả trả về từ OTP Service
/// </summary>
/// <param name="Success">Thành công hay thất bại</param>
/// <param name="Message">Thông báo cho người dùng</param>
/// <param name="TimeInSeconds">Thời gian (dùng cho cooldown hoặc expiry)</param>
public record OtpResult(bool Success, string Message, int TimeInSeconds = 0);
