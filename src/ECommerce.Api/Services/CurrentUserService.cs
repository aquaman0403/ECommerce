using System.Security.Claims;
using ECommerce.Application.Common.Interfaces;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ECommerce.Api.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid? UserId
    {
        get
        {
            var principal = httpContextAccessor.HttpContext?.User;
            if (principal == null)
            {
                return null;
            }

            var userClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub) ??
                            principal.FindFirst(ClaimTypes.NameIdentifier);
            
            if (userClaim == null)
            {
                return null;
            }
            
            if (Guid.TryParse(userClaim.Value, out var userId))
            {
                return userId;
            }

            return null;
        }
    }
}