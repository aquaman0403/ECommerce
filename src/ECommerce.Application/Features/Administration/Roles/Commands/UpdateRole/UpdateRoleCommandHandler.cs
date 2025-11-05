using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Roles.Commands.UpdateRole;

public class UpdateRoleCommandHandler(RoleManager<AppRole> roleManager) : IRequestHandler<UpdateRoleCommand>
{
    public async Task Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.Id.ToString());
        if (role == null)
        {
            throw new NotFoundException(nameof(AppRole), request.Id);
        }

        role.Name = request.Name;
        role.NormalizedName = request.Name.ToUpperInvariant();
        role.DisplayName = request.DisplayName!;

        await roleManager.UpdateAsync(role);
    }
}