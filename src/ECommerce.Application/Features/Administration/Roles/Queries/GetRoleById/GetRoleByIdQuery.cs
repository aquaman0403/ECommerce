using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Administration.Roles.Queries.GetRoleById;

public class GetRoleByIdQuery : IRequest<RoleDto>
{
    public Guid Id { get; set; }
}