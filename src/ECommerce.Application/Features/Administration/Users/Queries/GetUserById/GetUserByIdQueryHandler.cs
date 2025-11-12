using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler(UserManager<AppUser> userManager, IMapper mapper)
    : IRequestHandler<GetUserByIdQuery, UserDto>
{
    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new NotFoundException(nameof(AppUser), request.UserId);
        }

        var userDto = mapper.Map<UserDto>(user);

        var roles = await userManager.GetRolesAsync(user);
        userDto.Roles = roles.ToList();

        return userDto;
    }
}