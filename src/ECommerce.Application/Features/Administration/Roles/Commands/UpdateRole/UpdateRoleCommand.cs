using ECommerce.Application.Features.Administration.Roles.Shared;
using MediatR;

namespace ECommerce.Application.Features.Administration.Roles.Commands.UpdateRole;

public class UpdateRoleCommand : CreateUpdateRoleRequest, IRequest
{
    public Guid Id { get; set; }
}