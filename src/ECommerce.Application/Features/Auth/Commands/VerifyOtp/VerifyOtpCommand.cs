using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.VerifyOtp;

/// <summary>
/// Command xác thực OTP
/// </summary>
public class VerifyOtpCommand : IRequest<UserDto>
{
    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mã OTP không được để trống")]
    [Length(6, 6, ErrorMessage = "Mã OTP phải có 6 chữ số")]
    public string OtpCode { get; set; } = string.Empty;

    /// <summary>
    /// Loại OTP cần xác thực (mặc định: Register)
    /// </summary>
    public OtpType Type { get; set; } = OtpType.Register;
}