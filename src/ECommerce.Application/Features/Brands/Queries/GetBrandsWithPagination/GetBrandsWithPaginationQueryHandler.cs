using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Brands.Queries.GetBrandsWithPagination;

public class GetBrandsWithPaginationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetBrandsWithPaginationQuery, PagedResult<BrandDto>>
{
    public async Task<PagedResult<BrandDto>> Handle(GetBrandsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = unitOfWork.Brands.GetQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            query = query.Where(x => x.Name.Contains(request.Keyword));
        }

        query = ApplySorting(query, request.SortColumn, request.SortOrder);

        var dtoQuery = query.ProjectTo<BrandDto>(mapper.ConfigurationProvider);

        return await PagedResult<BrandDto>.CreateAsync(dtoQuery, request.PageNumber, request.PageSize);
    }

    private static IQueryable<Brand> ApplySorting(IQueryable<Brand> query, string? sortColumn, string? sortOrder)
    {
        var isDesc = sortOrder?.ToLower() == "desc";

        return sortColumn?.ToLower() switch
        {
            "name" => isDesc ? query.OrderByDescending(b => b.Name) : query.OrderBy(b => b.Name),
            "ispublished" => isDesc ? query.OrderByDescending(b => b.IsPublished) : query.OrderBy(b => b.IsPublished),
            _ => query.OrderBy(b => b.Name)
        };
    }
}