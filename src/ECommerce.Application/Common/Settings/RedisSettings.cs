namespace ECommerce.Application.Common.Settings;

/// <summary>
/// Cấu hình Redis
/// </summary>
public class RedisSettings
{
    /// <summary>
    /// Connection string cho Redis (ví dụ: localhost:6379)
    /// </summary>
    public string ConnectionString { get; set; } = "localhost:6379";

    /// <summary>
    /// Prefix cho các key OTP trong Redis
    /// </summary>
    public string OtpKeyPrefix { get; set; } = "otp:";

    /// <summary>
    /// Instance name cho Redis
    /// </summary>
    public string InstanceName { get; set; } = "ECommerce:";
}
