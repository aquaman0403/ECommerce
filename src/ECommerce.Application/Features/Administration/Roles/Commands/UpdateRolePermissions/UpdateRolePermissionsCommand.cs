using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Administration.Roles.Commands.UpdateRolePermissions;

public class UpdateRolePermissionsCommand : IRequest
{
    public Guid RoleId { get; set; }
    public List<RoleClaimsDto> RoleClaims { get; set; } = [];
}