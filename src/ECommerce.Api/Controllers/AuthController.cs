using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Common.Settings;
using ECommerce.Application.Features.Auth.Commands.ChangePassword;
using ECommerce.Application.Features.Auth.Commands.DeactivateAccount;
using ECommerce.Application.Features.Auth.Commands.ForgotPassword;
using ECommerce.Application.Features.Auth.Commands.Login;
using ECommerce.Application.Features.Auth.Commands.Logout;
using ECommerce.Application.Features.Auth.Commands.RefreshToken;
using ECommerce.Application.Features.Auth.Commands.Register;
using ECommerce.Application.Features.Auth.Commands.ResendOtp;
using ECommerce.Application.Features.Auth.Commands.ResetPassword;
using ECommerce.Application.Features.Auth.Commands.UpdateProfile;
using ECommerce.Application.Features.Auth.Commands.VerifyOtp;
using ECommerce.Application.Features.Auth.Queries.GetMyProfile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(IOptions<JwtTokenSettings> jwtTokenSettings) : ApiControllerBase
{
    private readonly JwtTokenSettings _jwtTokenSettings = jwtTokenSettings.Value;

    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterCommand command)
    {
        var userDto = await Mediator.Send(command);
        var response = ApiResponse<UserDto>.Success(userDto, "Đăng ký thành công.");
        return CreatedAtAction(nameof(Register), new { id = userDto.Id }, response);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginCommand command)
    {
        var result = await Mediator.Send(command);
        SetRefreshTokenCookie(result.RefreshToken);
        var response = ApiResponse<object>.Success(result, "Đăng nhập thành công.");
        return Ok(response);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<RefreshTokenResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest? body = null)
    {
        // Lấy RefreshToken từ body hoặc cookie
        var refreshToken = body?.RefreshToken ?? Request.Cookies["RefreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(ApiResponse.Fail("Refresh Token không được cung cấp.", "Unauthorized"));
        }

        var result = await Mediator.Send(new RefreshTokenCommand(refreshToken));

        // Cập nhật cookie với RefreshToken mới
        SetRefreshTokenCookie(result.RefreshToken);

        var response = ApiResponse<RefreshTokenResponse>.Success(result, "Làm mới token thành công.");
        return Ok(response);
    }


    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout()
    {
        await Mediator.Send(new LogoutCommand());

        // Xóa cookie RefreshToken
        Response.Cookies.Delete("RefreshToken");

        return Ok(ApiResponse.Success("Đăng xuất thành công."));
    }

    [HttpPost("verify-otp")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VerifyOtp(VerifyOtpCommand command)
    {
        var userDto = await Mediator.Send(command);
        var response = ApiResponse<UserDto>.Success(userDto, "Xác thực tài khoản thành công.");
        return Ok(response);
    }

    [HttpPost("resend-otp")]
    [ProducesResponseType(typeof(ApiResponse<OtpResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResendOtp(ResendOtpCommand command)
    {
        var result = await Mediator.Send(command);
        if (result.Success)
        {
            return Ok(ApiResponse<OtpResult>.Success(result, result.Message));
        }

        return BadRequest(ApiResponse<OtpResult>.Fail(result.Message, "BadRequest"));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMyProfile()
    {
        var userDto = await Mediator.Send(new GetMyProfileQuery());
        return Ok(ApiResponse<UserDto>.Success(userDto, "Lấy thông tin thành công"));
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordCommand command)
    {
        await Mediator.Send(command);
        return Ok(ApiResponse.Success("Đổi mật khẩu thành công"));
    }

    private void SetRefreshTokenCookie(string refreshToken)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddDays(_jwtTokenSettings.RefreshTokenExpiryDays),
            Secure = true,
            SameSite = SameSiteMode.Strict
        };
        Response.Cookies.Append("RefreshToken", refreshToken, cookieOptions);
    }

    /// <summary>
    /// Cập nhật thông tin profile
    /// </summary>
    [HttpPut("profile")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command)
    {
        var userDto = await Mediator.Send(command);
        return Ok(ApiResponse<UserDto>.Success(userDto, "Cập nhật thông tin thành công."));
    }

    /// <summary>
    /// Yêu cầu reset password - gửi OTP qua email
    /// </summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(ApiResponse<OtpResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(ApiResponse<OtpResult>.Success(result, result.Message));
    }

    /// <summary>
    /// Reset password bằng OTP
    /// </summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command)
    {
        await Mediator.Send(command);
        return Ok(ApiResponse.Success("Đặt lại mật khẩu thành công. Vui lòng đăng nhập lại."));
    }

    /// <summary>
    /// Vô hiệu hóa tài khoản (soft delete)
    /// </summary>
    [HttpDelete("account")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeactivateAccount([FromBody] DeactivateAccountCommand command)
    {
        await Mediator.Send(command);
        Response.Cookies.Delete("RefreshToken");

        return Ok(ApiResponse.Success("Tài khoản đã được vô hiệu hóa."));
    }
}