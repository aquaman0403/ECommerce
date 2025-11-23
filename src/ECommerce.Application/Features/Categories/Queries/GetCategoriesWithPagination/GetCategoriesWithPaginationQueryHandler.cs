using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoriesWithPagination;

public class GetCategoriesWithPaginationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetCategoriesWithPaginationQuery, PagedResult<CategoryDto>>
{
    public async Task<PagedResult<CategoryDto>> Handle(GetCategoriesWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = unitOfWork.Categories.GetQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            query = query.Where(x => x.Name.Contains(request.Keyword));
        }

        query = ApplySorting(query, request.SortColumn, request.SortOrder);

        var dtoQuery = query.ProjectTo<CategoryDto>(mapper.ConfigurationProvider);

        return await PagedResult<CategoryDto>.CreateAsync(dtoQuery, request.PageNumber, request.PageSize);
    }
    
    private static IQueryable<Category> ApplySorting(IQueryable<Category> query, string? sortColumn, string? sortOrder)
    {
        var isDesc = sortOrder?.ToLower() == "desc";

        return sortColumn?.ToLower() switch
        {
            "name" => isDesc ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
            "displayorder" => isDesc ? query.OrderByDescending(c => c.DisplayOrder) : query.OrderBy(c => c.DisplayOrder),
            "ispublished" => isDesc ? query.OrderByDescending(c => c.IsPublished) : query.OrderBy(c => c.IsPublished),
            _ => query.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
        };
    }
}