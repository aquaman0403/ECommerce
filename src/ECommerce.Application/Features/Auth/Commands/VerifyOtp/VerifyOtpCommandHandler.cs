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
public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, UserDto>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IMapper _mapper;
    private readonly IOtpService _otpService;

    public VerifyOtpCommandHandler(
        UserManager<AppUser> userManager,
        IMapper mapper,
        IOtpService otpService)
    {
        _userManager = userManager;
        _mapper = mapper;
        _otpService = otpService;
    }

    public async Task<UserDto> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            throw new NotFoundException($"Không tìm thấy người dùng với email {request.Email}.");
        }

        // Xử lý theo loại OTP
        switch (request.Type)
        {
            case OtpType.Register:
                return await HandleRegisterOtpAsync(user, request);
            case OtpType.ResetPassword:
            case OtpType.ChangeEmail:
            case OtpType.TwoFactorAuth:
                // Các loại OTP khác có thể được xử lý tương tự
                throw new BadRequestException($"Loại OTP {request.Type} chưa được hỗ trợ đầy đủ.", ErrorCodes.BadRequest);
            default:
                throw new BadRequestException("Loại OTP không hợp lệ.", ErrorCodes.BadRequest);
        }
    }

    private async Task<UserDto> HandleRegisterOtpAsync(AppUser user, VerifyOtpCommand request)
    {
        if (user.IsActive)
        {
            throw new BadRequestException("Tài khoản này đã được kích hoạt.", ErrorCodes.BadRequest);
        }

        // Xác thực OTP qua service
        var result = await _otpService.VerifyAsync(request.Email, request.OtpCode, request.Type);
        
        if (!result.Success)
        {
            throw new BadRequestException(result.Message, ErrorCodes.BadRequest);
        }

        // Kích hoạt tài khoản
        user.IsActive = true;
        user.EmailConfirmed = true;
        
        // Xóa OTP cũ trong AppUser (backward compatibility cleanup)
        user.OtpCode = null;
        user.OtpExpiryTime = null;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            throw new ValidationException(updateResult.Errors.Select(e => e.Description));
        }

        var roles = await _userManager.GetRolesAsync(user);
        var userDto = _mapper.Map<UserDto>(user);
        userDto.Roles = roles.ToList();
        return userDto;
    }
}