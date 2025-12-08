namespace ECommerce.Domain.Enums;

/// <summary>
/// Các loại OTP được hỗ trợ trong hệ thống
/// </summary>
public enum OtpType
{
    /// <summary>
    /// Xác thực đăng ký tài khoản
    /// </summary>
    Register = 0,

    /// <summary>
    /// Đặt lại mật khẩu
    /// </summary>
    ResetPassword = 1,

    /// <summary>
    /// Thay đổi email
    /// </summary>
    ChangeEmail = 2,

    /// <summary>
    /// Xác thực 2 bước
    /// </summary>
    TwoFactorAuth = 3
}
