using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Common.Settings;
using ECommerce.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services.Otp;

/// <summary>
/// Service chính điều phối tất cả các thành phần OTP
/// </summary>
public class OtpService : IOtpService
{
    private readonly IOtpGenerator _generator;
    private readonly IOtpHasher _hasher;
    private readonly IOtpSender _sender;
    private readonly IOtpStorage _storage;
    private readonly OtpSettings _settings;
    private readonly ILogger<OtpService> _logger;

    public OtpService(
        IOtpGenerator generator,
        IOtpHasher hasher,
        IOtpSender sender,
        IOtpStorage storage,
        IOptions<OtpSettings> settings,
        ILogger<OtpService> logger)
    {
        _generator = generator;
        _hasher = hasher;
        _sender = sender;
        _storage = storage;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<OtpResult> CreateAndSendAsync(string email, OtpType type, Guid? userId = null)
    {
        try
        {
            // Kiểm tra cooldown
            if (!await _storage.CanResendAsync(email, type, _settings.ResendCooldownSeconds))
            {
                var remaining = await _storage.GetRemainingCooldownAsync(email, type, _settings.ResendCooldownSeconds);
                return new OtpResult(
                    false,
                    $"Vui lòng đợi {remaining} giây trước khi yêu cầu OTP mới.",
                    remaining);
            }

            // Sinh OTP
            var otp = _generator.Generate(_settings.OtpLength);
            
            // Hash OTP
            var hashedOtp = _hasher.Hash(otp);
            
            // Lưu vào database
            await _storage.SaveAsync(userId, email, hashedOtp, type, _settings.ExpiresInSeconds);
            
            // Gửi OTP
            await _sender.SendAsync(email, otp, _settings.ExpiresInSeconds, type);
            
            _logger.LogInformation("OTP created and sent for {Email}, Type: {Type}", email, type);
            
            return new OtpResult(true, "Đã gửi mã OTP thành công.", _settings.ExpiresInSeconds);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create and send OTP for {Email}", email);
            return new OtpResult(false, "Gửi OTP thất bại. Vui lòng thử lại sau.", 0);
        }
    }

    public async Task<OtpResult> ResendAsync(string email, OtpType type)
    {
        return await CreateAndSendAsync(email, type, null);
    }

    public async Task<OtpResult> VerifyAsync(string email, string otp, OtpType type)
    {
        try
        {
            var isValid = await _storage.VerifyAndMarkUsedAsync(email, type, otp);
            
            if (isValid)
            {
                _logger.LogInformation("OTP verified successfully for {Email}, Type: {Type}", email, type);
                return new OtpResult(true, "Xác thực OTP thành công.");
            }
            
            _logger.LogWarning("OTP verification failed for {Email}, Type: {Type}", email, type);
            return new OtpResult(false, "Mã OTP không chính xác hoặc đã hết hạn.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying OTP for {Email}", email);
            return new OtpResult(false, "Xác thực OTP thất bại. Vui lòng thử lại sau.");
        }
    }

    public async Task DeleteAsync(string email, OtpType type)
    {
        await _storage.DeleteAsync(email, type);
        _logger.LogInformation("Deleted OTP for {Email}, Type: {Type}", email, type);
    }
}
