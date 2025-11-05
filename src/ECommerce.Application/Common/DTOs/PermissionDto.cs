namespace ECommerce.Application.Common.DTOs;

public class PermissionDto
{
    public Guid RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public List<RoleClaimsDto> RoleClaims { get; set; } = [];
}