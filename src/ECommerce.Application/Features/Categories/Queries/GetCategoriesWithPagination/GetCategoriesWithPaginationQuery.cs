using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoriesWithPagination;

public class GetCategoriesWithPaginationQuery : IRequest<PagedResult<CategoryDto>>
{
    public string? Keyword { get; set; }
    public int PageNumber { get; set; } = 1;
    public int? PageSize { get; set; } = 10;
    public string? SortColumn { get; set; }
    public string? SortOrder { get; set; } = "asc";
}