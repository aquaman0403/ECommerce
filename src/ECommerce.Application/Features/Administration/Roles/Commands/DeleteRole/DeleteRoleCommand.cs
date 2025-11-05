using MediatR;

namespace ECommerce.Application.Features.Administration.Roles.Commands.DeleteRole;

public class DeleteRoleCommand : IRequest
{
    public Guid Id { get; set; }
}