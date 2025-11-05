using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Roles.Queries.GetRoleById;

public class GetRoleByIdQueryHandler(RoleManager<AppRole> roleManager, IMapper mapper)
    : IRequestHandler<GetRoleByIdQuery, RoleDto>
{
    public async Task<RoleDto> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.Id.ToString());
        return role == null ? throw new NotFoundException(nameof(AppRole), request.Id) : mapper.Map<RoleDto>(role);
    }
}