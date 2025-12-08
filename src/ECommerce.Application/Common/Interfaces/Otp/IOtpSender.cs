using ECommerce.Domain.Enums;

namespace ECommerce.Application.Common.Interfaces.Otp;

/// <summary>
/// Interface gửi OTP qua email/SMS
/// </summary>
public interface IOtpSender
{
    /// <summary>
    /// Gửi mã OTP đến người nhận
    /// </summary>
    /// <param name="to">Email hoặc số điện thoại</param>
    /// <param name="otp">Mã OTP (plaintext)</param>
    /// <param name="expiresInSeconds">Thời gian hết hạn</param>
    /// <param name="type">Loại OTP</param>
    /// <returns>True nếu gửi thành công</returns>
    Task<bool> SendAsync(string to, string otp, int expiresInSeconds, OtpType type);
}
