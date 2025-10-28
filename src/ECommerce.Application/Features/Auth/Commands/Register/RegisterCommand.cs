using System.ComponentModel.DataAnnotations;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Register;

public class RegisterCommand : IRequest<Guid>
{
    [Required] public string FirstName { get; set; } = string.Empty;
    [Required] public string LastName { get; set; } = string.Empty;
    [Required] [EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}