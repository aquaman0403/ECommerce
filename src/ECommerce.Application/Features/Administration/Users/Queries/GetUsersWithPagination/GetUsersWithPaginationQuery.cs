using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Administration.Users.Queries.GetUsersWithPagination;

public class GetUsersWithPaginationQuery : IRequest<PagedResult<UserDto>>
{
    public string? Keyword { get; set; }
    public int PageNumber { get; set; } = 1;
    public int? PageSize { get; set; } = 10;
}