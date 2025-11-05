using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Roles.Commands.DeleteRole;

public class DeleteRoleCommandHandler(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
    : IRequestHandler<DeleteRoleCommand>
{
    public async Task Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.Id.ToString());
        if (role == null)
        {
            throw new NotFoundException(nameof(AppRole), request.Id);
        }

        var usersInRole = await userManager.GetUsersInRoleAsync(role.Name!);
        if (usersInRole.Any())
        {
            throw new BadRequestException($"Không thể xoá vai trò {role.Name} vì đang được gán cho người dùng");
        }

        await roleManager.DeleteAsync(role);
    }
}