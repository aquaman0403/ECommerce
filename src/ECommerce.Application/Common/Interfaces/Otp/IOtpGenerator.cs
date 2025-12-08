namespace ECommerce.Application.Common.Interfaces.Otp;

/// <summary>
/// Interface sinh mã OTP
/// </summary>
public interface IOtpGenerator
{
    /// <summary>
    /// Sinh mã OTP với độ dài cho trước
    /// </summary>
    /// <param name="length">Độ dài mã OTP</param>
    /// <returns>Mã OTP</returns>
    string Generate(int length);
}
