using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products.Commands.CreateProduct;
using ECommerce.Application.Features.Products.Queries.GetProductById;
using ECommerce.Application.Features.Products.Queries.GetProductsWithPagination;
using ECommerce.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(ISender mediator) : ControllerBase
{
    [HttpGet("paging")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductsPaging([FromQuery] GetProductsWithPaginationQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(ApiResponse<PagedResult<ProductDto>>.Success(result));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductById(Guid id)
    {
        var result = await mediator.Send(new GetProductByIdQuery { Id = id });
        return Ok(ApiResponse<ProductDto>.Success(result));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Products.Create)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
    {
        var productDto = await mediator.Send(command);
        var response = ApiResponse<ProductDto>.Success(productDto, "Tạo sản phẩm thành công");

        return CreatedAtAction(nameof(GetProductById), new { id = productDto.Id }, response);
    }
}