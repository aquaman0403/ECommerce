using ECommerce.Domain.Common;

namespace ECommerce.Application.Common.DTOs;

public class RoleClaimsDto
{
    public string Type { get; set; } = Permissions.ClaimType;
    public string Value { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool Selected { get; set; }
}