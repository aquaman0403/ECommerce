using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Coupons.Commands.CreateCoupon;
using ECommerce.Application.Features.Coupons.Commands.DeleteCoupon;
using ECommerce.Application.Features.Coupons.Commands.UpdateCoupon;
using ECommerce.Application.Features.Coupons.Queries.GetAllCoupons;
using ECommerce.Application.Features.Coupons.Queries.GetAvailableCoupons;
using ECommerce.Application.Features.Coupons.Queries.GetCouponById;
using ECommerce.Application.Features.Coupons.Queries.GetCouponsWithPagination;
using ECommerce.Application.Features.Coupons.Queries.ValidateCoupon;
using ECommerce.Application.Features.Coupons.Shared;
using ECommerce.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/coupons")]
public class CouponsController : ApiControllerBase
{
    /// <summary>
    /// (Admin) Lấy tất cả mã giảm giá.
    /// </summary>
    [HttpGet("all")]
    [Authorize(Policy = Permissions.Coupons.View)]
    public async Task<IActionResult> GetAllCoupons([FromQuery] bool? onlyActive = null)
    {
        var coupons = await Mediator.Send(new GetAllCouponsQuery { OnlyActive = onlyActive });
        return Ok(ApiResponse<List<CouponDto>>.Success(coupons));
    }
    
    /// <summary>
    /// (User) Lấy danh sách mã giảm giá khả dụng cho user hiện tại.
    /// </summary>
    [HttpGet("available")]
    [Authorize]
    public async Task<IActionResult> GetAvailableCoupons([FromQuery] decimal? orderAmount)
    {
        var coupons = await Mediator.Send(new GetAvailableCouponsQuery { OrderAmount = orderAmount });
        return Ok(ApiResponse<List<CouponDto>>.Success(coupons));
    }
    
    /// <summary>
    /// (Admin) Lấy danh sách mã giảm giá phân trang.
    /// </summary>
    [HttpGet("paging")]
    [Authorize(Policy = Permissions.Coupons.View)]
    public async Task<IActionResult> GetCouponsPaging([FromQuery] GetCouponsWithPaginationQuery query)
    {
        var pagedResult = await Mediator.Send(query);
        return Ok(ApiResponse<PagedResult<CouponDto>>.Success(pagedResult));
    }
    
    /// <summary>
    /// (Admin) Lấy chi tiết mã giảm giá theo ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Coupons.View)]
    public async Task<IActionResult> GetCouponById(Guid id)
    {
        var coupon = await Mediator.Send(new GetCouponByIdQuery { Id = id });
        return Ok(ApiResponse<CouponDto>.Success(coupon));
    }
    
    /// <summary>
    /// (User) Kiểm tra mã giảm giá có hợp lệ không.
    /// </summary>
    [HttpGet("validate/{code}")]
    [Authorize]
    public async Task<IActionResult> ValidateCoupon(string code, [FromQuery] decimal? orderAmount)
    {
        var result = await Mediator.Send(new ValidateCouponQuery { Code = code, OrderAmount = orderAmount });
        return Ok(ApiResponse<CouponValidationResult>.Success(result));
    }
    
    /// <summary>
    /// (Admin) Tạo mã giảm giá mới.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Permissions.Coupons.Create)]
    public async Task<IActionResult> CreateCoupon([FromBody] CreateCouponCommand command)
    {
        var couponDto = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetCouponById), new { id = couponDto.Id },
            ApiResponse<CouponDto>.Success(couponDto, "Tạo mã giảm giá thành công."));
    }
    
    /// <summary>
    /// (Admin) Cập nhật mã giảm giá.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Coupons.Edit)]
    public async Task<IActionResult> UpdateCoupon(Guid id, [FromBody] CreateUpdateCouponRequest request)
    {
        var command = new UpdateCouponCommand
        {
            Id = id,
            Code = request.Code,
            Description = request.Description,
            DiscountType = request.DiscountType,
            DiscountValue = request.DiscountValue,
            MaxDiscountAmount = request.MaxDiscountAmount,
            MinOrderAmount = request.MinOrderAmount,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            UsageLimit = request.UsageLimit,
            IsActive = request.IsActive
        };
        var couponDto = await Mediator.Send(command);
        return Ok(ApiResponse<CouponDto>.Success(couponDto, "Cập nhật mã giảm giá thành công."));
    }
    
    /// <summary>
    /// (Admin) Xóa mã giảm giá.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Coupons.Delete)]
    public async Task<IActionResult> DeleteCoupon(Guid id)
    {
        await Mediator.Send(new DeleteCouponCommand { Id = id });
        return Ok(ApiResponse.Success("Xóa mã giảm giá thành công."));
    }
}