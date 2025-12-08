using System.Security.Cryptography;
using ECommerce.Application.Common.Interfaces.Otp;

namespace ECommerce.Infrastructure.Services.Otp;

/// <summary>
/// Sinh mã OTP chỉ chứa số (0-9)
/// </summary>
public class NumericOtpGenerator : IOtpGenerator
{
    public string Generate(int length)
    {
        if (length <= 0)
            throw new ArgumentException("Length must be greater than 0", nameof(length));

        var digits = new char[length];
        var randomBytes = new byte[length];
        
        // Sử dụng RandomNumberGenerator thay vì Random để bảo mật hơn
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        
        for (var i = 0; i < length; i++)
        {
            digits[i] = (char)('0' + (randomBytes[i] % 10));
        }
        
        return new string(digits);
    }
}
