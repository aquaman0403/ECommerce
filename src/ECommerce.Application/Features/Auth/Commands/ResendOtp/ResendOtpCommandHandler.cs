using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.ResendOtp;

/// <summary>
/// Handler xử lý gửi lại OTP
/// </summary>
public class ResendOtpCommandHandler : IRequestHandler<ResendOtpCommand, OtpResult>
{
    private readonly IOtpService _otpService;

    public ResendOtpCommandHandler(IOtpService otpService)
    {
        _otpService = otpService;
    }

    public async Task<OtpResult> Handle(ResendOtpCommand request, CancellationToken cancellationToken)
    {
        return await _otpService.ResendAsync(request.Email, request.Type);
    }
}
