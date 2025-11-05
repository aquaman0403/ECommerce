using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Administration.Roles.Queries.GetRolesWithPagination;

public class GetRolesWithPaginationQueryHandler(RoleManager<AppRole> roleManager, IMapper mapper)
    : IRequestHandler<GetRolesWithPaginationQuery, PagedResult<RoleDto>>
{
    public async Task<PagedResult<RoleDto>> Handle(GetRolesWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = roleManager.Roles;
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            query = query.Where(x => x.Name!.Contains(request.Keyword));
        }

        var dtoQuery = query.ProjectTo<RoleDto>(mapper.ConfigurationProvider);

        return await PagedResult<RoleDto>.CreateAsync(dtoQuery, request.PageNumber, request.PageSize);
    }
}