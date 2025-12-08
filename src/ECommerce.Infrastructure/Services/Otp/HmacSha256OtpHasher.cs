using System.Security.Cryptography;
using System.Text;
using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Application.Common.Settings;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services.Otp;

/// <summary>
/// Hash OTP sử dụng HMAC-SHA256
/// Nhanh hơn BCrypt và phù hợp cho OTP ngắn hạn
/// </summary>
public class HmacSha256OtpHasher : IOtpHasher
{
    private readonly byte[] _key;

    public HmacSha256OtpHasher(IOptions<OtpSettings> options)
    {
        _key = Encoding.UTF8.GetBytes(options.Value.HashKey);
    }

    public string Hash(string otp)
    {
        using var hmac = new HMACSHA256(_key);
        var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(otp));
        return Convert.ToBase64String(hashBytes);
    }

    public bool Verify(string otp, string hashedOtp)
    {
        var computedHash = Hash(otp);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computedHash),
            Encoding.UTF8.GetBytes(hashedOtp));
    }
}
