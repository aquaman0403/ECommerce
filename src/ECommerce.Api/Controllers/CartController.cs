using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Cart.Commands.AddItemToCart;
using ECommerce.Application.Features.Cart.Commands.ClearCart;
using ECommerce.Application.Features.Cart.Commands.RemoveItemFromCart;
using ECommerce.Application.Features.Cart.Commands.RemoveMultipleItems;
using ECommerce.Application.Features.Cart.Commands.UpdateCartItem;
using ECommerce.Application.Features.Cart.Queries.GetCart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController : ApiControllerBase
{
    // Lấy giỏ hàng hiện tại của người dùng
    [HttpGet]
    public async Task<IActionResult> GetMyCart()
    {
        var cart = await Mediator.Send(new GetCartQuery());
        return Ok(ApiResponse<CartDto>.Success(cart));
    }

    // Thêm sản phẩm vào giỏ hàng
    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddItemToCartCommand command)
    {
        var cart = await Mediator.Send(command);
        return Ok(ApiResponse<CartDto>.Success(cart, "Đã thêm vào giỏ hàng.")); 
    }
    
    // Cập nhật số lượng sản phẩm trong giỏ hàng
    [HttpPut("items")]
    public async Task<IActionResult> UpdateItem([FromBody] UpdateCartItemCommand command)
    {
        var cart = await Mediator.Send(command);
        return Ok(ApiResponse<CartDto>.Success(cart, "Cập nhật giỏ hàng thành công."));
    }
    
    // Xoá một sản phẩm ra khỏi rỏ hàng
    [HttpDelete("items/{skuId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid skuId)
    {
        var cart = await Mediator.Send(new RemoveItemFromCartCommand { SkuId = skuId });
        return Ok(ApiResponse<CartDto>.Success(cart, "Đã xoá sản phẩm ra khỏi rỏ hàng."));
    }
    
    // Xoá toàn bộ sản phẩm ra khỏi rỏ hàng
    [HttpDelete()]
    public async Task<IActionResult> ClearCart()
    {
        var cart = await Mediator.Send(new ClearCartCommand());
        return Ok(ApiResponse<CartDto>.Success(cart, "Đã xoá toàn bộ sản phẩm ra khỏi rỏ hàng"));
    }
    
    // Xoá nhiều sản phẩm ra khỏi rỏ hàng
    [HttpDelete("items")]
    public async Task<IActionResult> RemoveMultipleItems([FromBody] RemoveMultipleItemsCommand command)
    {
        var cart = await Mediator.Send(command);
        return Ok(ApiResponse<CartDto>.Success(cart, "Đã xoá sản phẩm"));
    }
    
}