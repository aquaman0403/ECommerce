using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Administration.Roles.Queries.GetRolePermissions;

public class GetRolePermissionsQuery : IRequest<PermissionDto>
{
    public Guid RoleId { get; set; }
}