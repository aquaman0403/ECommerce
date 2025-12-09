using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.ResendOtp;

/// <summary>
/// Handler xử lý gửi lại OTP
/// </summary>
public class ResendOtpCommandHandler(IOtpService otpService) : IRequestHandler<ResendOtpCommand, OtpResult>
{
    public async Task<OtpResult> Handle(ResendOtpCommand request, CancellationToken cancellationToken)
    {
        return await otpService.ResendAsync(request.Email, request.Type);
    }
}
