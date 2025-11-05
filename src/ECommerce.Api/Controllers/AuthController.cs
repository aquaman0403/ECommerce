using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Auth.Commands.ChangePassword;
using ECommerce.Application.Features.Auth.Commands.Login;
using ECommerce.Application.Features.Auth.Commands.Register;
using ECommerce.Application.Features.Auth.Commands.VerifyOtp;
using ECommerce.Application.Features.Auth.Queries.GetMyProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ISender mediator) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterCommand command)
    {
        var userDto = await mediator.Send(command);
        var response = ApiResponse<UserDto>.Success(userDto, "Đăng ký thành công.");
        return CreatedAtAction(nameof(Register), new { id = userDto.Id }, response);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginCommand command)
    {
        var result = await mediator.Send(command);
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddDays(7),
            Secure = true,
            SameSite = SameSiteMode.Strict
        };
        Response.Cookies.Append("RefreshToken", result.RefreshToken, cookieOptions);
        var response = ApiResponse<object>.Success(result, "Đăng nhập thành công.");
        return Ok(response);
    }
    
    [HttpPost("verify-otp")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VerifyOtp(VerifyOtpCommand command)
    {
        var userDto = await mediator.Send(command);
        var response = ApiResponse<UserDto>.Success(userDto, "Xác thực tài khoản thành công.");
        return Ok(response);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMyProfile()
    {
        var userDto = await mediator.Send(new GetMyProfileQuery());
        return Ok(ApiResponse<UserDto>.Success(userDto, "Lấy thông tin thành công"));
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordCommand command)
    {
        await mediator.Send(command);
        return Ok(ApiResponse.Success("Đổi mật khẩu thành công"));
    }
}