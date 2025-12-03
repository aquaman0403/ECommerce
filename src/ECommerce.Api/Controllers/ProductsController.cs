using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products.Commands.CreateProduct;
using ECommerce.Application.Features.Products.Commands.CreateProductSku;
using ECommerce.Application.Features.Products.Commands.DeleteProduct;
using ECommerce.Application.Features.Products.Commands.DeleteProductSku;
using ECommerce.Application.Features.Products.Commands.UpdateProduct;
using ECommerce.Application.Features.Products.Commands.UpdateProductSku;
using ECommerce.Application.Features.Products.Queries.GetProductById;
using ECommerce.Application.Features.Products.Queries.GetProductsWithPagination;
using ECommerce.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ApiControllerBase
{
    [HttpGet("paging")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductsPaging([FromQuery] GetProductsWithPaginationQuery query)
    {
        var result = await Mediator.Send(query);
        return Ok(ApiResponse<PagedResult<ProductDto>>.Success(result));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductById(Guid id)
    {
        var result = await Mediator.Send(new GetProductByIdQuery { Id = id });
        return Ok(ApiResponse<ProductDto>.Success(result));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Products.Create)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
    {
        var productDto = await Mediator.Send(command);
        var response = ApiResponse<ProductDto>.Success(productDto, "Tạo sản phẩm thành công");

        return CreatedAtAction(nameof(GetProductById), new { id = productDto.Id }, response);
    }

    [HttpPut("{id:guid}/info")]
    [Authorize(Policy = Permissions.Products.Edit)]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductCommand command)
    {
        command.Id = id;
        var result = await Mediator.Send(command);
        return Ok(ApiResponse<ProductDto>.Success(result, "Cập nhật sản phẩm thành công"));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Delete)]
    public async Task<IActionResult> DeleteProduct(Guid id)
    {
        await Mediator.Send(new DeleteProductCommand { Id = id });
        return Ok(ApiResponse.Success("Xoá sản phẩm thành công"));
    }

    [HttpPost("{id:guid}/skus")]
    [Authorize(Policy = Permissions.Products.Edit)]
    public async Task<IActionResult> CreateSku(Guid id, [FromBody] CreateProductSkuCommand command)
    {
        command.ProductId = id;
        var skuDto = await Mediator.Send(command);

        return Ok(ApiResponse<SkuDto>.Success(skuDto, "Thêm biến thể thành công."));
    }

    [HttpPut("{id:guid}/skus/{skuId:guid}")]
    [Authorize(Policy = Permissions.Products.Edit)]
    public async Task<IActionResult> UpdateSku(Guid id, Guid skuId, [FromBody] UpdateProductSkuCommand command)
    {
        command.ProductId = id;
        command.SkuId = skuId;

        var skuDto = await Mediator.Send(command);
        return Ok(ApiResponse<SkuDto>.Success(skuDto, "Cập nhật biến thể thành công."));
    }

    [HttpDelete("{id:guid}/skus/{skuId:guid}")]
    [Authorize(Policy = Permissions.Products.Edit)]
    public async Task<IActionResult> DeleteSku(Guid id, Guid skuId)
    {
        await Mediator.Send(new DeleteProductSkuCommand { ProductId = id, SkuId = skuId });
        return Ok(ApiResponse.Success("Xóa biến thể thành công."));
    }
}