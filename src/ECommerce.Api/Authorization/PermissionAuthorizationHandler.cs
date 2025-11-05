using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Api.Authorization;

public class PermissionAuthorizationHandler(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (!context.User.Identity!.IsAuthenticated)
        {
            return;
        }

        var userIdClaim = context.User.FindFirst(JwtRegisteredClaimNames.Sub)
                          ?? context.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            return;
        }

        var user = await userManager.FindByIdAsync(userIdClaim.Value);
        if (user == null)
        {
            return;
        }

        var roles = await userManager.GetRolesAsync(user!);
        if (roles.Contains(Roles.Admin))
        {
            context.Succeed(requirement);
            return;
        }

        var allPermissions = new List<Claim>();
        foreach (var role in roles)
        {
            var roleEntity = await roleManager.FindByNameAsync(role);
            var roleClaims = await roleManager.GetClaimsAsync(roleEntity!);
            allPermissions.AddRange(roleClaims);
        }

        var permissions = allPermissions.Where(x =>
            x.Type == Permissions.ClaimType && x.Value == requirement.Permission && x.Issuer == "LOCAL AUTHORITY");

        if (permissions.Any())
        {
            context.Succeed(requirement);
        }
    }
}