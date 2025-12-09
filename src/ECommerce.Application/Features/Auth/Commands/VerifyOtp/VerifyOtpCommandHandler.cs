using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Auth.Commands.VerifyOtp;

/// <summary>
/// Handler xác thực OTP sử dụng IOtpService
/// </summary>
public class VerifyOtpCommandHandler(UserManager<AppUser> userManager, IMapper mapper, IOtpService otpService)
    : IRequestHandler<VerifyOtpCommand, UserDto>
{
    public async Task<UserDto> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            throw new NotFoundException($"Không tìm thấy người dùng với email {request.Email}.");
        }

        // Xử lý theo loại OTP
        return request.Type switch
        {
            OtpType.Register => await HandleRegisterOtpAsync(user, request),
            OtpType.ResetPassword or OtpType.ChangeEmail or OtpType.TwoFactorAuth =>
                // Các loại OTP khác có thể được xử lý tương tự
                throw new BadRequestException($"Loại OTP {request.Type} chưa được hỗ trợ đầy đủ.",
                    ErrorCodes.BadRequest),
            _ => throw new BadRequestException("Loại OTP không hợp lệ.", ErrorCodes.BadRequest)
        };
    }

    private async Task<UserDto> HandleRegisterOtpAsync(AppUser user, VerifyOtpCommand request)
    {
        if (user.IsActive)
        {
            throw new BadRequestException("Tài khoản này đã được kích hoạt.", ErrorCodes.BadRequest);
        }

        // Xác thực OTP qua service
        var result = await otpService.VerifyAsync(request.Email, request.OtpCode, request.Type);
        
        if (!result.Success)
        {
            throw new BadRequestException(result.Message, ErrorCodes.BadRequest);
        }

        // Kích hoạt tài khoản
        user.IsActive = true;
        user.EmailConfirmed = true;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            throw new ValidationException(updateResult.Errors.Select(e => e.Description));
        }

        var roles = await userManager.GetRolesAsync(user);
        var userDto = mapper.Map<UserDto>(user);
        userDto.Roles = roles.ToList();
        return userDto;
    }
}