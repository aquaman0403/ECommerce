using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Reviews.Queries.GetAllReviewsAdmin;

public class GetAllReviewsAdminQueryHandler(
    IApplicationDbContext context,
    IMapper mapper)
    : IRequestHandler<GetAllReviewsAdminQuery, PagedResult<ReviewDto>>
{
    public async Task<PagedResult<ReviewDto>> Handle(GetAllReviewsAdminQuery request, CancellationToken cancellationToken)
    {
        var query = context.Reviews
            .Include(r => r.User)
            .Include(r => r.Product)
            .AsQueryable();

        if (request.IsHidden.HasValue)
            query = query.Where(r => r.IsHidden == request.IsHidden.Value);

        if (request.ProductId.HasValue)
            query = query.Where(r => r.ProductId == request.ProductId.Value);

        var totalItems = await query.CountAsync(cancellationToken);
        var pageSize = request.PageSize ?? 10;

        var reviews = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((request.PageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ReviewDto>(mapper.Map<List<ReviewDto>>(reviews), totalItems, request.PageNumber, pageSize);
    }
}
