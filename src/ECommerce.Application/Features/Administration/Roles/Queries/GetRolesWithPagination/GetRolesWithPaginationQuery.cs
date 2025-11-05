using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Administration.Roles.Queries.GetRolesWithPagination;

public class GetRolesWithPaginationQuery : IRequest<PagedResult<RoleDto>>
{
    public string? Keyword { get; set; }
    public int PageNumber { get; set; } = 1;
    public int? PageSize { get; set; } = 10;
}