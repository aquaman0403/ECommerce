using ECommerce.Application.Common.DTOs;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public UserDto User { get; set; } = null!;
}