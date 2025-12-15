using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Wishlist.Commands.AddToWishlist;
using ECommerce.Application.Features.Wishlist.Commands.MoveToCart;
using ECommerce.Application.Features.Wishlist.Commands.RemoveFromWishlist;
using ECommerce.Application.Features.Wishlist.Queries.CheckWishlistItem;
using ECommerce.Application.Features.Wishlist.Queries.GetWishlist;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/wishlist")]
public class WishlistController : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetWishlist()
    {
        var items = await Mediator.Send(new GetWishlistQuery());
        return Ok(ApiResponse<List<WishlistItemDto>>.Success(items));
    }

    [HttpPost]
    public async Task<IActionResult> AddToWishlist([FromBody] AddToWishlistCommand command)
    {
        await Mediator.Send(command);
        return Ok(ApiResponse.Success("Đã thêm vào danh sách yêu thích."));
    }

    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> RemoveFromWishlist(Guid productId)
    {
        await Mediator.Send(new RemoveFromWishlistCommand { ProductId = productId });
        return Ok(ApiResponse.Success("Đã xóa khỏi danh sách yêu thích."));
    }

    [HttpGet("check/{productId:guid}")]
    public async Task<IActionResult> CheckWishlistItem(Guid productId)
    {
        var exists = await Mediator.Send(new CheckWishlistItemQuery { ProductId = productId });
        return Ok(ApiResponse<bool>.Success(exists));
    }

    [HttpPost("{productId:guid}/move-to-cart")]
    public async Task<IActionResult> MoveToCart(Guid productId, [FromBody] MoveToCartRequest? request)
    {
        var cart = await Mediator.Send(new MoveToCartCommand
        {
            ProductId = productId,
            SkuId = request?.SkuId,
            Quantity = request?.Quantity ?? 1
        });
        return Ok(ApiResponse<CartDto>.Success(cart, "Đã chuyển vào giỏ hàng."));
    }
}

public record MoveToCartRequest(Guid? SkuId, int Quantity = 1);