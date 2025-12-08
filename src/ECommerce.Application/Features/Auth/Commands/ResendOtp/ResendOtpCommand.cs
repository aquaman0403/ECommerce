using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.ResendOtp;

/// <summary>
/// Command gửi lại OTP
/// </summary>
public class ResendOtpCommand : IRequest<OtpResult>
{
    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Loại OTP cần gửi lại
    /// </summary>
    public OtpType Type { get; set; } = OtpType.Register;
}
