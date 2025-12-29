using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Reviews.Commands.CreateReview;
using ECommerce.Application.Features.Reviews.Commands.DeleteReview;
using ECommerce.Application.Features.Reviews.Commands.HideReview;
using ECommerce.Application.Features.Reviews.Commands.ReplyReview;
using ECommerce.Application.Features.Reviews.Commands.UpdateReview;
using ECommerce.Application.Features.Reviews.Queries.GetAllReviewsAdmin;
using ECommerce.Application.Features.Reviews.Queries.GetMyReviews;
using ECommerce.Application.Features.Reviews.Queries.GetProductReviews;
using ECommerce.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ApiControllerBase
{
    // ==================================================================
    // PUBLIC APIs
    // ==================================================================

    /// <summary>
    /// Lấy reviews của sản phẩm (tự động hiển thị, không cần duyệt)
    /// </summary>
    [HttpGet("product/{productId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductReviews(Guid productId)
    {
        var result = await Mediator.Send(new GetProductReviewsQuery { ProductId = productId });
        return Ok(ApiResponse<ProductReviewsResponse>.Success(result));
    }

    // ==================================================================
    // USER APIs
    // ==================================================================

    /// <summary>
    /// Lấy danh sách reviews của tôi
    /// </summary>
    [HttpGet("my-reviews")]
    [Authorize]
    public async Task<IActionResult> GetMyReviews()
    {
        var reviews = await Mediator.Send(new GetMyReviewsQuery());
        return Ok(ApiResponse<List<ReviewDto>>.Success(reviews));
    }

    /// <summary>
    /// Tạo đánh giá (chỉ user đã mua và nhận hàng mới được đánh giá)
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewCommand command)
    {
        var review = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetProductReviews), new { productId = review.ProductId },
            ApiResponse<ReviewDto>.Success(review, "Đánh giá thành công."));
    }

    /// <summary>
    /// Cập nhật đánh giá của tôi
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> UpdateReview(Guid id, [FromBody] UpdateReviewCommand command)
    {
        command.Id = id;
        var review = await Mediator.Send(command);
        return Ok(ApiResponse<ReviewDto>.Success(review, "Cập nhật đánh giá thành công."));
    }

    /// <summary>
    /// Xóa đánh giá của tôi
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteReview(Guid id)
    {
        await Mediator.Send(new DeleteReviewCommand { Id = id });
        return Ok(ApiResponse.Success("Đã xóa đánh giá."));
    }

    // ==================================================================
    // ADMIN APIs
    // ==================================================================

    /// <summary>
    /// (Admin) Lấy tất cả reviews với filter
    /// </summary>
    [HttpGet("/api/admin/reviews")]
    [Authorize(Policy = Permissions.Reviews.View)]
    public async Task<IActionResult> GetAllReviewsAdmin([FromQuery] GetAllReviewsAdminQuery query)
    {
        var result = await Mediator.Send(query);
        return Ok(ApiResponse<PagedResult<ReviewDto>>.Success(result));
    }

    /// <summary>
    /// (Admin) Ẩn/Hiện review vi phạm
    /// </summary>
    [HttpPut("/api/admin/reviews/{id:guid}/visibility")]
    [Authorize(Policy = Permissions.Reviews.Delete)]
    public async Task<IActionResult> ToggleVisibility(Guid id, [FromBody] HideReviewRequest request)
    {
        var review = await Mediator.Send(new HideReviewCommand { Id = id, IsHidden = request.IsHidden });
        var message = request.IsHidden ? "Đã ẩn đánh giá." : "Đã hiện đánh giá.";
        return Ok(ApiResponse<ReviewDto>.Success(review, message));
    }

    /// <summary>
    /// (Admin) Phản hồi review
    /// </summary>
    [HttpPost("/api/admin/reviews/{id:guid}/reply")]
    [Authorize(Policy = Permissions.Reviews.Reply)]
    public async Task<IActionResult> ReplyReview(Guid id, [FromBody] ReplyReviewCommand command)
    {
        command.Id = id;
        var review = await Mediator.Send(command);
        return Ok(ApiResponse<ReviewDto>.Success(review, "Đã gửi phản hồi."));
    }
}

public record HideReviewRequest(bool IsHidden);
