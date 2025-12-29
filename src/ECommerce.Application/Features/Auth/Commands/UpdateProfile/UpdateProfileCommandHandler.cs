using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Auth.Commands.UpdateProfile;

public class UpdateProfileCommandHandler(
    UserManager<AppUser> userManager,
    IMapper mapper,
    ICurrentUserService currentUserService)
    : IRequestHandler<UpdateProfileCommand, UserDto>
{
    public async Task<UserDto> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Không thể xác định người dùng");
        var user = await userManager.FindByIdAsync(userId.ToString()) ??
                   throw new NotFoundException(nameof(AppUser), userId);

        if (request.FirstName != null)
            user.FirstName = request.FirstName;
        if (request.LastName != null)
            user.LastName = request.LastName;
        if (request.Avatar != null)
            user.Avatar = request.Avatar;
        if (request.DateOfBirth.HasValue)
            user.DateOfBirth = request.DateOfBirth;
        if (request.Gender != null)
            user.Gender = request.Gender;
        if (request.PhoneNumber != null)
            user.PhoneNumber = request.PhoneNumber;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new ValidationException(result.Errors.Select(e => e.Description));


        var userDto = mapper.Map<UserDto>(user);
        userDto.Roles = (await userManager.GetRolesAsync(user)).ToList();

        return userDto;
    }
}