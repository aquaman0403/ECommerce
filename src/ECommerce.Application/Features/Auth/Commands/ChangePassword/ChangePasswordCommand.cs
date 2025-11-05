using System.ComponentModel.DataAnnotations;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.ChangePassword;

public class ChangePasswordCommand : IRequest
{
    [Required(ErrorMessage = "Mật khẩu cũ không được để trống")]
    [DataType(DataType.Password)]
    public string OldPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu mới không được để trống")]
    [MinLength(8, ErrorMessage = "Mật khẩu mới phải có ít nhất 8 ký tự")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Xác nhận mật khẩu không được để trống")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Mật khẩu mới và xác nhận mật khẩu không khớp.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}