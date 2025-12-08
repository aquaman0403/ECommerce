using ECommerce.Domain.Enums;

namespace ECommerce.Application.Common.Interfaces.Otp;

/// <summary>
/// Interface lưu trữ OTP vào database
/// </summary>
public interface IOtpStorage
{
    /// <summary>
    /// Lưu OTP mới vào database
    /// </summary>
    Task SaveAsync(Guid? userId, string email, string hashedOtp, OtpType type, int expiresInSeconds);

    /// <summary>
    /// Lấy mã OTP đã hash từ database
    /// </summary>
    Task<string?> GetAsync(string email, OtpType type);

    /// <summary>
    /// Xác thực OTP và đánh dấu đã sử dụng nếu hợp lệ
    /// </summary>
    Task<bool> VerifyAndMarkUsedAsync(string email, OtpType type, string otp);

    /// <summary>
    /// Xóa tất cả OTP của email theo loại
    /// </summary>
    Task DeleteAsync(string email, OtpType type);

    /// <summary>
    /// Kiểm tra có thể gửi lại OTP hay chưa (cooldown)
    /// </summary>
    Task<bool> CanResendAsync(string email, OtpType type, int cooldownSeconds);

    /// <summary>
    /// Lấy thời gian còn lại của cooldown
    /// </summary>
    Task<int> GetRemainingCooldownAsync(string email, OtpType type, int cooldownSeconds);
}
