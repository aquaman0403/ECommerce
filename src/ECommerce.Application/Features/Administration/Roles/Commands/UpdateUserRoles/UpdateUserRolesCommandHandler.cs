using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Roles.Commands.UpdateUserRoles;

public class UpdateUserRolesCommandHandler(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    : IRequestHandler<UpdateUserRolesCommand>
{
    public async Task Handle(UpdateUserRolesCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new NotFoundException(nameof(AppUser), request.UserId);
        }

        foreach (var roleName in request.Roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                throw new BadRequestException($"Vai trò: {roleName} không tồn tại");
            }
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        var rolesToRemove = currentRoles.Except(request.Roles).ToList();
        if (rolesToRemove.Count != 0)
        {
            if (rolesToRemove.Contains(Domain.Common.Roles.Admin) &&
                (await userManager.GetRolesAsync(user)).Contains(Domain.Common.Roles.Admin))
            {
                throw new BadRequestException("Không thể tự xóa vai trò Admin.");
            }

            var removeResult = await userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeResult.Succeeded)
            {
                throw new ValidationException(removeResult.Errors.Select(e => e.Description));
            }
        }
        
        var rolesToAdd = request.Roles.Except(currentRoles).ToList();
        if (rolesToAdd.Count != 0)
        {
            var addResult = await userManager.AddToRolesAsync(user, rolesToAdd);

            if (!addResult.Succeeded)
            {
                throw new ValidationException(addResult.Errors.Select(e => e.Description));
            }
        }
    }
}