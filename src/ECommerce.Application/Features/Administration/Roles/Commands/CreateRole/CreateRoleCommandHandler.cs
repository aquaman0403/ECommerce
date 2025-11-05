using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Roles.Commands.CreateRole;

public class CreateRoleCommandHandler(
    RoleManager<AppRole> roleManager,
    IMapper mapper) : IRequestHandler<CreateRoleCommand, RoleDto>
{
    public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var normalizedRoleName = request.Name.ToUpperInvariant();
        var existingRole = await roleManager.FindByNameAsync(normalizedRoleName);
        if (existingRole != null)
        {
            throw new BadRequestException($"Vai trò {request.Name} đã tồn tại", ErrorCodes.BadRequest);
        }

        var newRole = new AppRole
        {
            Name = request.Name,
            NormalizedName = normalizedRoleName,
            DisplayName = request.DisplayName!
        };

        var result = await roleManager.CreateAsync(newRole);
        if (!result.Succeeded)
        {
            throw new ValidationException(result.Errors.Select(e => e.Description));
        }

        var roleDto = mapper.Map<RoleDto>(newRole);
        return roleDto;
    }
}