using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Auth.Commands.VerifyOtp;

public class VerifyOtpCommandHandler(UserManager<AppUser> userManager, IMapper mapper)
    : IRequestHandler<VerifyOtpCommand, UserDto>
{
    public async Task<UserDto> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            throw new NotFoundException($"Không tìm thấy người dùng với email {request.Email}.");
        }
        if (user.IsActive)
        {
            throw new BadRequestException("Tài khoản này đã được kích hoạt.", ErrorCodes.BadRequest);
        }
        if (user.OtpExpiryTime == null || user.OtpExpiryTime < DateTime.UtcNow)
        {
            throw new BadRequestException("Mã OTP đã hết hạn. Vui lòng thử lại.", ErrorCodes.BadRequest);
        }
        if (user.OtpCode != request.OtpCode)
        {
            throw new BadRequestException("Mã OTP không chính xác.", ErrorCodes.BadRequest);
        }
        user.IsActive = true;
        user.EmailConfirmed = true;
        user.OtpCode = null;
        user.OtpExpiryTime = null;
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