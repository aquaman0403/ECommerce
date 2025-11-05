using System.Security.Claims;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Roles.Commands.UpdateRolePermissions;

public class UpdateRolePermissionsCommandHandler(RoleManager<AppRole> roleManager)
    : IRequestHandler<UpdateRolePermissionsCommand>
{
    public async Task Handle(UpdateRolePermissionsCommand request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.RoleId.ToString());
        if (role == null)
        {
            throw new NotFoundException(nameof(AppRole), request.RoleId);
        }
        
        if (role.Name == Domain.Common.Roles.Admin)
        {
            throw new BadRequestException("Không thể thay đổi quyền của vai trò Admin.");
        }

        var currentClaims = await roleManager.GetClaimsAsync(role);
        var permissionClaims = currentClaims.Where(c => c.Type == Permissions.ClaimType);
        foreach (var claim in permissionClaims)
        {
            await roleManager.RemoveClaimAsync(role, claim);
        }

        var selectedClaims = request.RoleClaims.Where(a => a.Selected).ToList();
        foreach (var claim in selectedClaims)
        {
            await roleManager.AddClaimAsync(role, new Claim(Permissions.ClaimType, claim.Value));
        }
    }
}