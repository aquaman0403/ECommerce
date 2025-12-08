using System.Security.Claims;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateAccessToken(IEnumerable<Claim> claims);
    string GenerateRefreshToken();
    ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    string HashToken(string token);
    bool VerifyHashedToken(string token, string hashedToken);
}