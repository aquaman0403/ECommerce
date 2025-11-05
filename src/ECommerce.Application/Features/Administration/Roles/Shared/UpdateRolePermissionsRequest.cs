using ECommerce.Application.Common.DTOs;

namespace ECommerce.Application.Features.Administration.Roles.Shared;

public class UpdateRolePermissionsRequest
{
    public List<RoleClaimsDto> RoleClaims { get; set; } = [];
}