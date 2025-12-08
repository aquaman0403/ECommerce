using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Features.Auth.Commands.Register;

/// <summary>
/// Handler xử lý đăng ký tài khoản mới với OTP Service
/// </summary>
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, UserDto>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IMapper _mapper;
    private readonly IOtpService _otpService;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(
        UserManager<AppUser> userManager,
        IMapper mapper,
        IOtpService otpService,
        ILogger<RegisterCommandHandler> logger)
    {
        _userManager = userManager;
        _mapper = mapper;
        _otpService = otpService;
        _logger = logger;
    }

    public async Task<UserDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            throw new BadRequestException("Email đã được sử dụng.", ErrorCodes.BadRequest);
        }

        if (!string.IsNullOrEmpty(request.UserName) && request.UserName != request.Email)
        {
            var existingUserByUsername = await _userManager.FindByNameAsync(request.UserName);
            if (existingUserByUsername != null)
            {
                throw new BadRequestException("Tên đăng nhập đã được sử dụng.", ErrorCodes.BadRequest);
            }
        }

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
            // Không còn lưu OTP trong AppUser nữa
            OtpCode = null,
            OtpExpiryTime = null
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new ValidationException(result.Errors.Select(e => e.Description));
        }

        await _userManager.AddToRoleAsync(user, Roles.Customer);

        // Sử dụng OTP Service mới để tạo và gửi OTP
        try
        {
            var otpResult = await _otpService.CreateAndSendAsync(
                user.Email!,
                OtpType.Register,
                user.Id);
            
            if (!otpResult.Success)
            {
                _logger.LogWarning("Failed to send OTP for {Email}: {Message}", user.Email, otpResult.Message);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send OTP email to {Email}. User registration still succeeded.", user.Email);
        }

        var userDto = _mapper.Map<UserDto>(user);
        userDto.Roles = [Roles.Customer];
        return userDto;
    }
}