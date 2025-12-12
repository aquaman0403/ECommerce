using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;
using ECommerce.Application.Features.Orders.Queries.GetOrderByIdForAdmin;
using ECommerce.Application.Features.Orders.Queries.GetOrdersWithPagination;
using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

/// <summary>
/// API quản lý đơn hàng dành cho Admin
/// </summary>
[ApiController]
[Route("api/admin/orders")]
[Authorize(Policy = Permissions.Orders.ViewAll)]
public class AdminOrderController : ApiControllerBase
{
    /// <summary>
    /// Lấy danh sách đơn hàng với phân trang và filter
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] GetOrdersWithPaginationQuery query)
    {
        var result = await Mediator.Send(query);
        return Ok(ApiResponse<PagedResult<OrderDto>>.Success(result));
    }

    /// <summary>
    /// Xem chi tiết đơn hàng bất kỳ
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderById(Guid id)
    {
        var order = await Mediator.Send(new GetOrderByIdForAdminQuery { OrderId = id });
        return Ok(ApiResponse<OrderDto>.Success(order));
    }

    /// <summary>
    /// Cập nhật trạng thái đơn hàng
    /// </summary>
    [HttpPut("{id:guid}/status")]
    [Authorize(Policy = Permissions.Orders.EditStatus)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] AdminUpdateStatusRequest request)
    {
        var order = await Mediator.Send(new UpdateOrderStatusCommand
        {
            OrderId = id,
            NewStatus = request.Status,
            TrackingNumber = request.TrackingNumber
        });
        return Ok(ApiResponse<OrderDto>.Success(order, "Đã cập nhật trạng thái."));
    }
}

public record AdminUpdateStatusRequest(OrderStatus Status, string? TrackingNumber);
