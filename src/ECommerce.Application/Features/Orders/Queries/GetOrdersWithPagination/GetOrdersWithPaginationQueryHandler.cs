using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Orders.Queries.GetOrdersWithPagination;

public class GetOrdersWithPaginationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetOrdersWithPaginationQuery, PagedResult<OrderDto>>
{
    public async Task<PagedResult<OrderDto>> Handle(
        GetOrdersWithPaginationQuery request, 
        CancellationToken cancellationToken)
    {
        var query = unitOfWork.Orders.GetQueryable()
            .Include(o => o.OrderItems)
            .AsQueryable();

        // Filter theo status
        if (request.Status.HasValue)
            query = query.Where(o => o.Status == request.Status.Value);

        // Filter theo search
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(o => 
                o.OrderNumber.ToLower().Contains(search) ||
                o.ShippingRecipientName.ToLower().Contains(search) ||
                o.ShippingPhoneNumber.Contains(search));
        }

        // Filter theo date range
        if (request.FromDate.HasValue)
            query = query.Where(o => o.CreatedAt >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(o => o.CreatedAt <= request.ToDate.Value.AddDays(1));

        // Sort theo mới nhất
        query = query.OrderByDescending(o => o.CreatedAt);

        // Pagination using PagedResult
        var projectedQuery = query.ProjectTo<OrderDto>(mapper.ConfigurationProvider);
        return await PagedResult<OrderDto>.CreateAsync(projectedQuery, request.PageNumber, request.PageSize);
    }
}
