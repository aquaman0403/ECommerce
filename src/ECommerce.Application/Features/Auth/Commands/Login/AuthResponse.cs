using ECommerce.Application.Common.DTOs;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public class AuthResponse
{
    public UserDto User { get; set; } = null!;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}