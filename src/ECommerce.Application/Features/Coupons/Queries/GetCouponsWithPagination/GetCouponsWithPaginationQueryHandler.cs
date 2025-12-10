using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Queries.GetCouponsWithPagination;

public class GetCouponsWithPaginationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetCouponsWithPaginationQuery, PagedResult<CouponDto>>
{
    public async Task<PagedResult<CouponDto>> Handle(GetCouponsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        var query = unitOfWork.Coupons.GetQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            query = query.Where(c =>
                c.Code.Contains(request.Keyword)
                || (c.Description != null && c.Description.Contains(request.Keyword)));
        }

        if (request.IsActive.HasValue)
        {
            query = ApplySorting(query, request.SortColumn, request.SortOrder);
        }

        query = ApplySorting(query, request.SortColumn, request.SortOrder);
        var dtoQuery = query.ProjectTo<CouponDto>(mapper.ConfigurationProvider);

        return await PagedResult<CouponDto>.CreateAsync(dtoQuery, request.PageNumber, request.PageSize);
    }

    private static IQueryable<Coupon> ApplySorting(IQueryable<Coupon> query, string? sortColumn, string? sortOrder)
    {
        var isDesc = sortOrder?.ToLower() == "desc";
        return sortColumn?.ToLower() switch
        {
            "code" => isDesc ? query.OrderByDescending(c => c.Code) : query.OrderBy(c => c.Code),
            "discountvalue" => isDesc
                ? query.OrderByDescending(c => c.DiscountValue)
                : query.OrderBy(c => c.DiscountValue),
            "startdate" => isDesc ? query.OrderByDescending(c => c.StartDate) : query.OrderBy(c => c.StartDate),
            "enddate" => isDesc ? query.OrderByDescending(c => c.EndDate) : query.OrderBy(c => c.EndDate),
            "isactive" => isDesc ? query.OrderByDescending(c => c.IsActive) : query.OrderBy(c => c.IsActive),
            _ => query.OrderBy(c => c.Code)
        };
    }
}