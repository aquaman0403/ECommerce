using System.ComponentModel.DataAnnotations;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.DeactivateAccount;

public class DeactivateAccountCommand : IRequest
{
    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    
    /// <summary>
    /// Lý do hủy tài khoản (tùy chọn)
    /// </summary>
    [MaxLength(500)]
    public string? Reason { get; set; }
}