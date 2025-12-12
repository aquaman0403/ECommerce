using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Orders.Commands.BuyNow;
using ECommerce.Application.Features.Orders.Commands.CancelOrder;
using ECommerce.Application.Features.Orders.Commands.CreateOrder;
using ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;
using ECommerce.Application.Features.Orders.Queries.GetOrderById;
using ECommerce.Application.Features.Orders.Queries.GetUserOrders;
using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrderController : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var orders = await Mediator.Send(new GetUserOrdersQuery());
        return Ok(ApiResponse<List<OrderDto>>.Success(orders));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderById(Guid id)
    {
        var order = await Mediator.Send(new GetOrderByIdQuery { OrderId = id });
        return Ok(ApiResponse<OrderDto>.Success(order));
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
    {
        var order = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id },
            ApiResponse<OrderDto>.Success(order, "Đặt hàng thành công."));
    }

    [HttpPost("buy-now")]
    public async Task<IActionResult> BuyNow([FromBody] BuyNowCommand command)
    {
        var order = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id },
            ApiResponse<OrderDto>.Success(order, "Đặt hàng thành công."));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid id, [FromBody] CancelRequest? request)
    {
        var order = await Mediator.Send(new CancelOrderCommand { OrderId = id, Reason = request?.Reason });
        return Ok(ApiResponse<OrderDto>.Success(order, "Đã hủy đơn."));
    }
}

public record CancelRequest(string? Reason);