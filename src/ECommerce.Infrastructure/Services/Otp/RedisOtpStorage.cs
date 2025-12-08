using System.Text.Json;
using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Application.Common.Settings;
using ECommerce.Domain.Enums;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace ECommerce.Infrastructure.Services.Otp;

/// <summary>
/// Lưu trữ OTP sử dụng Redis với TTL tự động hết hạn
/// </summary>
public class RedisOtpStorage : IOtpStorage
{
    private readonly IDatabase _redis;
    private readonly IOtpHasher _hasher;
    private readonly RedisSettings _settings;

    public RedisOtpStorage(
        IConnectionMultiplexer connectionMultiplexer,
        IOtpHasher hasher,
        IOptions<RedisSettings> settings)
    {
        _redis = connectionMultiplexer.GetDatabase();
        _hasher = hasher;
        _settings = settings.Value;
    }

    /// <summary>
    /// Tạo key cho OTP trong Redis
    /// Format: otp:{email}:{type}
    /// </summary>
    private string GetOtpKey(string email, OtpType type)
        => $"{_settings.InstanceName}{_settings.OtpKeyPrefix}{email}:{type}";

    /// <summary>
    /// Tạo key cho cooldown trong Redis
    /// Format: otp:cooldown:{email}:{type}
    /// </summary>
    private string GetCooldownKey(string email, OtpType type)
        => $"{_settings.InstanceName}{_settings.OtpKeyPrefix}cooldown:{email}:{type}";

    public async Task SaveAsync(Guid? userId, string email, string hashedOtp, OtpType type, int expiresInSeconds)
    {
        var otpKey = GetOtpKey(email, type);
        var cooldownKey = GetCooldownKey(email, type);

        // Lưu OTP data
        var otpData = new OtpRedisData
        {
            UserId = userId,
            Email = email,
            Code = hashedOtp,
            Type = type,
            CreatedAt = DateTime.UtcNow
        };

        var json = JsonSerializer.Serialize(otpData);

        // Lưu OTP với TTL = expiresInSeconds
        await _redis.StringSetAsync(otpKey, json, TimeSpan.FromSeconds(expiresInSeconds));

        // Lưu cooldown key (dùng để check gửi lại)
        // Cooldown thường ngắn hơn expiry nên lưu riêng
        await _redis.StringSetAsync(cooldownKey, DateTime.UtcNow.ToString("O"), TimeSpan.FromSeconds(expiresInSeconds));
    }

    public async Task<string?> GetAsync(string email, OtpType type)
    {
        var otpKey = GetOtpKey(email, type);
        var json = await _redis.StringGetAsync(otpKey);

        if (json.IsNullOrEmpty)
            return null;

        var data = JsonSerializer.Deserialize<OtpRedisData>(json!);
        return data?.Code;
    }

    public async Task<bool> VerifyAndMarkUsedAsync(string email, OtpType type, string otp)
    {
        var hashedOtp = await GetAsync(email, type);
        if (hashedOtp == null)
            return false;

        var isValid = _hasher.Verify(otp, hashedOtp);
        if (!isValid)
            return false;

        // Xóa OTP sau khi verify thành công (tương đương mark as used)
        await DeleteAsync(email, type);
        return true;
    }

    public async Task DeleteAsync(string email, OtpType type)
    {
        var otpKey = GetOtpKey(email, type);
        var cooldownKey = GetCooldownKey(email, type);

        await _redis.KeyDeleteAsync(otpKey);
        await _redis.KeyDeleteAsync(cooldownKey);
    }

    public async Task<bool> CanResendAsync(string email, OtpType type, int cooldownSeconds)
    {
        var cooldownKey = GetCooldownKey(email, type);
        var lastResendStr = await _redis.StringGetAsync(cooldownKey);

        if (lastResendStr.IsNullOrEmpty)
            return true;

        if (!DateTime.TryParse(lastResendStr, out var lastResend))
            return true;

        var timeSinceLastResend = DateTime.UtcNow - lastResend;
        return timeSinceLastResend.TotalSeconds >= cooldownSeconds;
    }

    public async Task<int> GetRemainingCooldownAsync(string email, OtpType type, int cooldownSeconds)
    {
        var cooldownKey = GetCooldownKey(email, type);
        var lastResendStr = await _redis.StringGetAsync(cooldownKey);

        if (lastResendStr.IsNullOrEmpty)
            return 0;

        if (!DateTime.TryParse(lastResendStr, out var lastResend))
            return 0;

        var timeSinceLastResend = DateTime.UtcNow - lastResend;
        var remaining = cooldownSeconds - (int)timeSinceLastResend.TotalSeconds;
        return Math.Max(0, remaining);
    }

    /// <summary>
    /// Data model lưu trong Redis
    /// </summary>
    private class OtpRedisData
    {
        public Guid? UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public OtpType Type { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
