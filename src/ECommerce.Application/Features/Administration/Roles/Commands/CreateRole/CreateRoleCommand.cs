using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Administration.Roles.Shared;
using MediatR;

namespace ECommerce.Application.Features.Administration.Roles.Commands.CreateRole;

public class CreateRoleCommand : CreateUpdateRoleRequest, IRequest<RoleDto>
{
} 