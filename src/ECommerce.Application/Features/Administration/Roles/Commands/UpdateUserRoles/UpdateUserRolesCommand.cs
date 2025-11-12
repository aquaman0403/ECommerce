using System.ComponentModel.DataAnnotations;
using MediatR;

namespace ECommerce.Application.Features.Administration.Roles.Commands.UpdateUserRoles;

public class UpdateUserRolesCommand : IRequest
{
    [Required] public Guid UserId { get; set; }
    [Required] public List<string> Roles { get; set; } = [];
}