using System.ComponentModel.DataAnnotations;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public class LoginCommand : IRequest<AuthResponse>
{
    [Required] [EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}