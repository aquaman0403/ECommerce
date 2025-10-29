using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler(
    UserManager<AppUser> userManager,
    IMapper mapper,
    IEmailService emailService,
    ILogger<RegisterCommandHandler> logger) : IRequestHandler<RegisterCommand, UserDto>
{
    public async Task<UserDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            throw new BadRequestException("Email đã được sử dụng.", ErrorCodes.BadRequest);
        }

        if (!string.IsNullOrEmpty(request.UserName) && request.UserName != request.Email)
        {
            var existingUserByUsername = await userManager.FindByNameAsync(request.UserName);
            if (existingUserByUsername != null)
            {
                throw new BadRequestException("Tên đăng nhập đã được sử dụng.", ErrorCodes.BadRequest);
            }
        }

        var otpCode = new Random().Next(100000, 999999).ToString();
        var otpExpiryTime = DateTime.UtcNow.AddMinutes(10);

        var user = new AppUser
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.UserName,
            PhoneNumber = request.PhoneNumber,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            IsActive = false,
            CreatedAt = DateTime.UtcNow,
            OtpCode = otpCode,
            OtpExpiryTime = otpExpiryTime
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new ValidationException(result.Errors.Select(e => e.Description));
        }

        await userManager.AddToRoleAsync(user, Roles.Customer);

        try
        {
            await emailService.SendOtpEmailAsync(user.Email, otpCode);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send OTP email to {Email}. User registration still succeeded.", user.Email);
        }

        var userDto = mapper.Map<UserDto>(user);
        userDto.Roles = [Roles.Customer];
        return userDto;
    }
}