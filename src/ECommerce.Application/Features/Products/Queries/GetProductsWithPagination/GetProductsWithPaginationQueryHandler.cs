using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProductsWithPagination;

public class GetProductsWithPaginationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetProductsWithPaginationQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetProductsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = unitOfWork.Products.GetQueryable();

        // Filter
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            query = query.Where(p => p.Name.Contains(request.Keyword));
        }
        if (request.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == request.CategoryId.Value);
        }
        if (request.BrandId.HasValue)
        {
            query = query.Where(p => p.BrandId == request.BrandId.Value);
        }
        if (request.IsPublished.HasValue)
        {
            query = query.Where(p => p.IsPublished == request.IsPublished.Value);
        }

        // Sort
        query = ApplySorting(query, request.SortColumn, request.SortOrder);

        // Project & Paging
        var dtoQuery = query.ProjectTo<ProductDto>(mapper.ConfigurationProvider);

        return await PagedResult<ProductDto>.CreateAsync(dtoQuery, request.PageNumber, request.PageSize);
    }

    private static IQueryable<Domain.Entities.Product> ApplySorting(IQueryable<Domain.Entities.Product> query, string? column, string? order)
    {
        var isDesc = order?.ToLower() == "desc";
        return column?.ToLower() switch
        {
            "name" => isDesc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "price" => isDesc 
                ? query.OrderByDescending(p => p.Skus.Min(s => s.Price)) 
                : query.OrderBy(p => p.Skus.Min(s => s.Price)),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };
    }
}