namespace ECommerce.Application.Common.Settings;

/// <summary>
/// Cấu hình cho OTP Service
/// </summary>
public class OtpSettings
{
    /// <summary>
    /// Độ dài mã OTP (mặc định: 6)
    /// </summary>
    public int OtpLength { get; set; } = 6;

    /// <summary>
    /// Thời gian hết hạn OTP tính bằng giây (mặc định: 300 = 5 phút)
    /// </summary>
    public int ExpiresInSeconds { get; set; } = 300;

    /// <summary>
    /// Thời gian chờ giữa các lần gửi lại OTP tính bằng giây (mặc định: 60 = 1 phút)
    /// </summary>
    public int ResendCooldownSeconds { get; set; } = 60;

    /// <summary>
    /// Key bí mật dùng để hash OTP (nên đặt trong appsettings.json)
    /// </summary>
    public string HashKey { get; set; } = "DefaultOtpHashKey2024!";
}
