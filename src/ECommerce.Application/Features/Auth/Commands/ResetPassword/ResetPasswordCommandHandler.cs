using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordCommandHandler(UserManager<AppUser> userManager, IOtpService otpService)
    : IRequestHandler<ResetPasswordCommand>
{
    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email) ??
                   throw new NotFoundException(nameof(AppUser), request.Email);
        
        var otpResult = await otpService.VerifyAsync(request.Email, request.Otp, OtpType.ResetPassword);
        
        if (!otpResult.Success)
        {
            throw new ValidationException([otpResult.Message]);
        }
        
        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, request.NewPassword);
        
        if (!result.Succeeded)
        {
            throw new ValidationException(result.Errors.Select(e => e.Description));
        }
        
        await otpService.DeleteAsync(request.Email, OtpType.ResetPassword);
        
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await userManager.UpdateAsync(user);
    }
}