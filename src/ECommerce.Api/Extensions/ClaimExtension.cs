using System.ComponentModel;
using System.Reflection;
using System.Security.Claims;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Api.Extensions;

public static class ClaimExtension
{
    public static void GetPermissions(this List<RoleClaimsDto> allPermissions, Type policy)
    {
        var fields = policy.GetFields(BindingFlags.Static | BindingFlags.Public);
        foreach (var fi in fields)
        {
            var attribute = fi.GetCustomAttributes(typeof(DescriptionAttribute), true);
            var displayName = fi.GetValue(null)!.ToString();
            var attributes = fi.GetCustomAttributes(typeof(DescriptionAttribute), true);
            if (attributes.Length > 0)
            {
                var description = (DescriptionAttribute)attribute[0];
                displayName = description.Description;
            }
            
            allPermissions.Add(new RoleClaimsDto
            {
                Value = fi.GetValue(null)!.ToString(),
                Type = Permissions.ClaimType,
                DisplayName = displayName!
            });
        }
    }

    public static async Task AddPermissionClaim(this RoleManager<AppRole> roleManager, AppRole role, string permission)
    {
        var allClaims = await roleManager.GetClaimsAsync(role);
        if (!allClaims.Any(a => a.Type == Permissions.ClaimType && a.Value == permission))
        {
            await roleManager.AddClaimAsync(role, new Claim(Permissions.ClaimType, permission));
        }
    }
}