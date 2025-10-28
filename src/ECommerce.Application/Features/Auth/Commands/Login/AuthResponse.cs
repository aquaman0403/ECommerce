namespace ECommerce.Application.Features.Auth.Commands.Login;

public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}