namespace ECommerce.Application.Common.Interfaces.Otp;

/// <summary>
/// Interface hash và verify mã OTP
/// </summary>
public interface IOtpHasher
{
    /// <summary>
    /// Hash mã OTP
    /// </summary>
    /// <param name="otp">Mã OTP gốc</param>
    /// <returns>Mã OTP đã hash</returns>
    string Hash(string otp);

    /// <summary>
    /// Xác thực mã OTP với hash đã lưu
    /// </summary>
    /// <param name="otp">Mã OTP người dùng nhập</param>
    /// <param name="hashedOtp">Mã OTP đã hash trong DB</param>
    /// <returns>True nếu khớp</returns>
    bool Verify(string otp, string hashedOtp);
}
