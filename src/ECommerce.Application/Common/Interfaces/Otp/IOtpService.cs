using ECommerce.Application.Common.Models;
using ECommerce.Domain.Enums;

namespace ECommerce.Application.Common.Interfaces.Otp;

/// <summary>
/// Interface chính cho OTP Service
/// </summary>
public interface IOtpService
{
    /// <summary>
    /// Tạo và gửi OTP mới
    /// </summary>
    /// <param name="email">Email nhận OTP</param>
    /// <param name="type">Loại OTP</param>
    /// <param name="userId">ID người dùng (nullable)</param>
    /// <returns>Kết quả gửi OTP</returns>
    Task<OtpResult> CreateAndSendAsync(string email, OtpType type, Guid? userId = null);

    /// <summary>
    /// Gửi lại OTP
    /// </summary>
    Task<OtpResult> ResendAsync(string email, OtpType type);

    /// <summary>
    /// Xác thực OTP
    /// </summary>
    /// <param name="email">Email</param>
    /// <param name="otp">Mã OTP người dùng nhập</param>
    /// <param name="type">Loại OTP</param>
    /// <returns>Kết quả xác thực</returns>
    Task<OtpResult> VerifyAsync(string email, string otp, OtpType type);

    /// <summary>
    /// Xóa tất cả OTP của email theo loại
    /// </summary>
    Task DeleteAsync(string email, OtpType type);
}
