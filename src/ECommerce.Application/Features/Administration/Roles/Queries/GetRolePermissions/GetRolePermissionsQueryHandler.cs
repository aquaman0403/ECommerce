using System.ComponentModel;
using System.Reflection;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Roles.Queries.GetRolePermissions;

public class GetRolePermissionsQueryHandler(RoleManager<AppRole> roleManager)
    : IRequestHandler<GetRolePermissionsQuery, PermissionDto>
{
    public async Task<PermissionDto> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.RoleId.ToString());
        if (role == null)
            throw new NotFoundException(nameof(AppRole), request.RoleId);

        var model = new PermissionDto
        {
            RoleId = role.Id,
            RoleName = role.Name ?? string.Empty
        };

        var modules = typeof(Permissions).GetNestedTypes();
        var allPermissions = (from type in modules
            let moduleName = type.GetCustomAttribute<DescriptionAttribute>()?.Description ?? type.Name
            let fields = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            from fi in fields
            let value = fi.GetValue(null)?.ToString() ?? string.Empty
            let displayName = fi.GetCustomAttribute<DescriptionAttribute>()?.Description ?? fi.Name
            select new RoleClaimsDto { Value = value, DisplayName = displayName }).ToList();

        if (role.Name == Domain.Common.Roles.Admin)
        {
            foreach (var p in allPermissions)
            {
                p.Selected = true;
            }
            model.RoleClaims = allPermissions.OrderBy(x => x.Value).ToList();
        }
        else
        {
            var claims = await roleManager.GetClaimsAsync(role);
            var roleClaimValues = claims.Where(c => c.Type == Permissions.ClaimType).Select(c => c.Value).ToHashSet();

            foreach (var p in allPermissions.Where(p => roleClaimValues.Contains(p.Value)))
            {
                p.Selected = true;
            }
            
            model.RoleClaims = allPermissions.OrderBy(x => x.Value).ToList();
        }
        return model;
    }
}