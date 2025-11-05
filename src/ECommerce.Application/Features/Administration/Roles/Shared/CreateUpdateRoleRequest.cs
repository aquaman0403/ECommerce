using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Administration.Roles.Shared;

public class CreateUpdateRoleRequest
{
    [Required(ErrorMessage = "Tên vai trò không được để trống")]
    [MaxLength(100, ErrorMessage = "Tên vai trò không quá 100 ký tự")]
    public string Name { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
}