using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Users.Commands.DeleteUser;

public class DeleteUserCommandHandler(UserManager<AppUser> userManager)
    : IRequestHandler<DeleteUserCommand>
{
    public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new NotFoundException(nameof(AppUser), request.UserId);
        }

        var roles = await userManager.GetRolesAsync(user);
        if (roles.Contains(Domain.Common.Roles.Admin))
        {
            throw new BadRequestException("Không thể xóa tài khoản Quản trị viên.");
        }

        user.IsActive = false;
        user.DeletedAt = DateTime.UtcNow;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new ValidationException(result.Errors.Select(e => e.Description));
        }
    }
}