using System.Security.Claims;
using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public LoginCommandHandler(UserManager<AppUser> userManager, IJwtTokenGenerator jwtTokenGenerator,
        IApplicationDbContext context, RoleManager<AppRole> roleManager, IMapper mapper)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _context = context;
        _roleManager = roleManager;
        _mapper = mapper;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !user.IsActive || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedException("Email hoặc mật khẩu không hợp lệ.");
        }

        // Lấy role
        var roles = await _userManager.GetRolesAsync(user);

        // Tạo danh sách claims cơ bản
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Name, user.GetFullName()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Thêm roles vào claims
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        // Thêm các Permissions Claim từ role
        foreach (var roleName in roles)
        {
            var role = await _userManager.FindByNameAsync(roleName);
            if (role != null)
            {
                var roleClaims = await _userManager.GetClaimsAsync(role);
                var permissionClaims = roleClaims.Where(c => c.Type == Permissions.ClaimType);
                claims.AddRange(permissionClaims);
            }
        }

        // Tạo AccessToken
        var accessToken = _jwtTokenGenerator.GenerateAccessToken(claims);

        // Tao RefreshToken
        var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();

        // Lưu RefreshToken vào AppUser
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(14);
        user.LastLoginDate = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        
        var userDto = _mapper.Map<UserDto>(user);
        userDto.Roles = roles.ToList();

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            User = userDto
        };
    }
}