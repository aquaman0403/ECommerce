using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Auth.Queries.GetMyProfile;

public class GetMyProfileQueryHandler(
    ICurrentUserService currentUserService,
    UserManager<AppUser> userManager,
    IMapper mapper)
    : IRequestHandler<GetMyProfileQuery, UserDto>
{
    public async Task<UserDto> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null)
        {
            throw new UnauthorizedException("Không thể xác định người dùng");
        }

        var user = await userManager.FindByIdAsync(userId.Value.ToString());
        if (user == null)
        {
            throw new NotFoundException(nameof(AppUser), userId);
        }

        var userDto = mapper.Map<UserDto>(user);
        var roles = await userManager.GetRolesAsync(user);
        userDto.Roles = roles.ToList();

        return userDto;
    }
}