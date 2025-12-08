using System.Security.Cryptography;
using ECommerce.Application.Common.Interfaces.Otp;

namespace ECommerce.Infrastructure.Services.Otp;

/// <summary>
/// Sinh mã OTP chứa cả chữ và số (A-Z, a-z, 0-9)
/// </summary>
public class AlphanumericOtpGenerator : IOtpGenerator
{
    private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public string Generate(int length)
    {
        if (length <= 0)
            throw new ArgumentException("Length must be greater than 0", nameof(length));

        var result = new char[length];
        var randomBytes = new byte[length];
        
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        
        for (var i = 0; i < length; i++)
        {
            result[i] = Characters[randomBytes[i] % Characters.Length];
        }
        
        return new string(result);
    }
}
