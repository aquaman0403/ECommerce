using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetOrdersWithPagination;

public class GetOrdersWithPaginationQuery : IRequest<PagedResult<OrderDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    
    /// <summary>
    /// Filter theo status (optional)
    /// </summary>
    public OrderStatus? Status { get; set; }
    
    /// <summary>
    /// Tìm theo order number hoặc tên khách
    /// </summary>
    public string? Search { get; set; }
    
    /// <summary>
    /// Lọc từ ngày
    /// </summary>
    public DateTime? FromDate { get; set; }
    
    /// <summary>
    /// Lọc đến ngày
    /// </summary>
    public DateTime? ToDate { get; set; }
}
