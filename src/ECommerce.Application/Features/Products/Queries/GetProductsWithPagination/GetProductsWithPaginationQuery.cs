using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProductsWithPagination;

public class GetProductsWithPaginationQuery : IRequest<PagedResult<ProductDto>>
{
    public string? Keyword { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public bool? IsPublished { get; set; }
    
    public int PageNumber { get; set; } = 1;
    public int? PageSize { get; set; } = 10;
    public string? SortColumn { get; set; }
    public string? SortOrder { get; set; }
}