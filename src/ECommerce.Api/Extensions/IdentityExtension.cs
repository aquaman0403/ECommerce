using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECommerce.Api.Extensions;

public static class IdentityExtension
{
    public static string GetSpecificClaim(this ClaimsIdentity claimsIdentity, string claimType)
    {
        var claim = claimsIdentity.Claims.FirstOrDefault(x => x.Type == claimType);
        return (claim != null) ? claim.Value : string.Empty;
    }
    
    public static Guid GetUserId(this ClaimsPrincipal claimsPrincipal)
    {
        var userIdClaim = claimsPrincipal.FindFirst(JwtRegisteredClaimNames.Sub) ?? claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
        {
            throw new InvalidOperationException("Không tìm thấy Claim (sub/nameidentifier) chứa ID người dùng trong token.");
        }
        
        return Guid.TryParse(userIdClaim.Value, out var userId) ? userId : throw new FormatException("Claim ID người dùng không phải là định dạng GUID hợp lệ.");
    }
}