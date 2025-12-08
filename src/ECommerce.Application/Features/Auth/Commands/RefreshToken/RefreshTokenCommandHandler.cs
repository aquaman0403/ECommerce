using System.Security.Claims;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Settings;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ECommerce.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler(
    UserManager<AppUser> userManager,
    IJwtTokenGenerator jwtTokenGenerator,
    RoleManager<AppRole> roleManager,
    IApplicationDbContext dbContext,
    IOptions<JwtTokenSettings> jwtTokenSettings)
    : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    private readonly JwtTokenSettings _jwtTokenSettings = jwtTokenSettings.Value;

    public async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // Hash RefreshToken để so sánh với database
        var hashedRefreshToken = jwtTokenGenerator.HashToken(request.RefreshToken);

        // Tìm user có RefreshToken khớp trong database
        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == hashedRefreshToken, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedException("Refresh Token không hợp lệ.");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedException("Tài khoản đã bị vô hiệu hóa.");
        }

        // Kiểm tra RefreshToken đã hết hạn chưa
        if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            throw new UnauthorizedException("Refresh Token đã hết hạn. Vui lòng đăng nhập lại.");
        }

        // Lấy roles và tạo claims mới
        var roles = await userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Name, user.GetFullName()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        // Thêm permissions từ roles
        foreach (var roleName in roles)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null) continue;
            var roleClaims = await roleManager.GetClaimsAsync(role);
            var permissionClaims = roleClaims.Where(c => c.Type == Permissions.ClaimType);
            claims.AddRange(permissionClaims);
        }

        // Tạo AccessToken mới
        var newAccessToken = jwtTokenGenerator.GenerateAccessToken(claims);

        // Rotate RefreshToken (tạo mới để tăng bảo mật)
        var newRefreshToken = jwtTokenGenerator.GenerateRefreshToken();
        user.RefreshToken = jwtTokenGenerator.HashToken(newRefreshToken);
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtTokenSettings.RefreshTokenExpiryDays);
        await userManager.UpdateAsync(user);

        return new RefreshTokenResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }
}

