using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Features.Auth.Commands.DeactivateAccount;

public class DeactivateAccountCommandHandler(
    ICurrentUserService currentUserService,
    UserManager<AppUser> userManager,
    ILogger<DeactivateAccountCommandHandler> logger)
    : IRequestHandler<DeactivateAccountCommand>
{
    public async Task Handle(DeactivateAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Không thể xác định người dùng.");

        var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException(nameof(AppUser), userId);

        var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);
        
        if (!isPasswordValid)
        {
            throw new ValidationException(["Mật khẩu không chính xác."]);
        }

        user.IsActive = false;
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        
        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            throw new ValidationException(result.Errors.Select(e => e.Description));
        }

        if (!string.IsNullOrWhiteSpace(request.Reason))
        {
            logger.LogInformation("User {UserId} deactivated their account. Reason: {Reason}", userId, request.Reason);
        }
    }
}