using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Users.Commands.ToggleUserActiveStatus;

public class ToggleUserActiveStatusCommandHandler(UserManager<AppUser> userManager)
    : IRequestHandler<ToggleUserActiveStatusCommand, bool>
{
    public async Task<bool> Handle(ToggleUserActiveStatusCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new NotFoundException(nameof(AppUser), request.UserId);
        }

        var roles = await userManager.GetRolesAsync(user);
        if (roles.Contains(Domain.Common.Roles.Admin))
        {
            throw new BadRequestException("Không thể vô hiệu hóa tài khoản Quản trị viên.");
        }

        user.IsActive = !user.IsActive;
        var result = await userManager.UpdateAsync(user);
        return !result.Succeeded
            ? throw new ValidationException(result.Errors.Select(e => e.Description))
            : user.IsActive;
    }
}