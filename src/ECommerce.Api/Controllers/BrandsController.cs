using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Brands.Commands.CreateBrand;
using ECommerce.Application.Features.Brands.Commands.DeleteBrand;
using ECommerce.Application.Features.Brands.Commands.UpdateBrand;
using ECommerce.Application.Features.Brands.Queries.GetAllBrands;
using ECommerce.Application.Features.Brands.Queries.GetBrandById;
using ECommerce.Application.Features.Brands.Queries.GetBrandBySlug;
using ECommerce.Application.Features.Brands.Queries.GetBrandsWithPagination;
using ECommerce.Application.Features.Brands.Shared;
using ECommerce.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/brands")]
public class BrandsController : ApiControllerBase
{
    /// <summary>
    /// (Public) Lấy tất cả thương hiệu (dùng cho filter/dropdown).
    /// </summary>
    [HttpGet("all")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllBrands()
    {
        var brands = await Mediator.Send(new GetAllBrandsQuery());
        return Ok(ApiResponse<List<BrandDto>>.Success(brands));
    }

    /// <summary>
    /// (Admin) Lấy danh sách thương hiệu phân trang.
    /// </summary>
    [HttpGet("paging")]
    [Authorize(Policy = Permissions.Products.View)]
    public async Task<IActionResult> GetBrandsPaging([FromQuery] GetBrandsWithPaginationQuery query)
    {
        var pagedResult = await Mediator.Send(query);
        return Ok(ApiResponse<PagedResult<BrandDto>>.Success(pagedResult));
    }

    /// <summary>
    /// (Public) Lấy chi tiết thương hiệu.
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBrandById(Guid id)
    {
        var brand = await Mediator.Send(new GetBrandByIdQuery { Id = id });
        return Ok(ApiResponse<BrandDto>.Success(brand));
    }
    
    /// <summary>
    /// (Public) Lấy chi tiết thương hiệu theo slug.
    /// </summary>
    [HttpGet("{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBrandBySlug(string slug)
    {
        var brand = await Mediator.Send(new GetBrandBySlugQuery { Slug = slug });
        return Ok(ApiResponse<BrandDto>.Success(brand));
    }

    /// <summary>
    /// (Admin) Tạo thương hiệu mới.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Permissions.Products.Create)]
    public async Task<IActionResult> CreateBrand([FromBody] CreateBrandCommand command)
    {
        var brandDto = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetBrandById), new { id = brandDto.Id }, 
            ApiResponse<BrandDto>.Success(brandDto, "Tạo thương hiệu thành công."));
    }

    /// <summary>
    /// (Admin) Cập nhật thương hiệu.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Edit)]
    public async Task<IActionResult> UpdateBrand(Guid id, [FromBody] CreateUpdateBrandRequest request)
    {
        var command = new UpdateBrandCommand
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            LogoUrl = request.LogoUrl,
            IsPublished = request.IsPublished
        };
        var brandDto = await Mediator.Send(command);
        return Ok(ApiResponse<BrandDto>.Success(brandDto, "Cập nhật thương hiệu thành công."));
    }

    /// <summary>
    /// (Admin) Xóa (ẩn) thương hiệu.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Delete)]
    public async Task<IActionResult> DeleteBrand(Guid id)
    {
        await Mediator.Send(new DeleteBrandCommand { Id = id });
        return Ok(ApiResponse.Success("Xóa thương hiệu thành công."));
    }
}