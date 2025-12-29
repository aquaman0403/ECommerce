using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler(UserManager<AppUser> userManager, IOtpService otpService)
    : IRequestHandler<ForgotPasswordCommand, OtpResult>
{
    public async Task<OtpResult> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            return new OtpResult(
                Success: true,
                Message: "Nếu email tồn tại trong hệ thống, bạn sẽ nhận được mã OTP."
            );
        }

        // Kiem tra tai khoan co active khong?
        if (!user.IsActive)
        {
            return new OtpResult(
                Success: false,
                Message: "Tài khoản chưa được kích hoạt hoặc đã bị vô hiệu hóa."
            );
        }

        var result = await otpService.CreateAndSendAsync(request.Email, OtpType.ResetPassword, user.Id);
        return result;
    }
}