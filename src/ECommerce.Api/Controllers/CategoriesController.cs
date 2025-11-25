using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Categories.Commands.CreateCategory;
using ECommerce.Application.Features.Categories.Commands.DeleteCategory;
using ECommerce.Application.Features.Categories.Commands.UpdateCategory;
using ECommerce.Application.Features.Categories.Queries.GetAllCategories;
using ECommerce.Application.Features.Categories.Queries.GetCategoriesWithPagination;
using ECommerce.Application.Features.Categories.Queries.GetCategoryById;
using ECommerce.Application.Features.Categories.Queries.GetCategoryBySlug;
using ECommerce.Application.Features.Categories.Queries.GetRootCategories;
using ECommerce.Application.Features.Categories.Queries.GetSubCategories;
using ECommerce.Application.Features.Categories.Shared;
using ECommerce.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ApiControllerBase
{
    // ==================================================================
    // PUBLIC APIS (Dành cho Khách hàng - Không cần đăng nhập)
    // Base Route: /api/categories
    // ==================================================================

    /// <summary>
    /// (Public) Lấy danh sách các danh mục gốc (ParentId = null) để hiển thị Menu.
    /// </summary>
    [HttpGet("root")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<CategoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRootCategories()
    {
        var categories = await Mediator.Send(new GetRootCategoriesQuery());
        return Ok(ApiResponse<List<CategoryDto>>.Success(categories, "Lấy danh mục gốc thành công."));
    }

    /// <summary>
    /// (Public) Lấy danh sách danh mục con của một danh mục cha.
    /// </summary>
    [HttpGet("{parentId:guid}/sub-categories")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<CategoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubCategories(Guid parentId)
    {
        var categories = await Mediator.Send(new GetSubCategoriesQuery { ParentId = parentId });
        return Ok(ApiResponse<List<CategoryDto>>.Success(categories, "Lấy danh sách danh mục con thành công."));
    }

    /// <summary>
    /// (Public) Lấy thông tin chi tiết một danh mục theo slug.
    /// </summary>
    [HttpGet("{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCategoryBySlug(string slug)
    {
        var category = await Mediator.Send(new GetCategoryBySlugQuery { Slug = slug });
        return Ok(ApiResponse<CategoryDto>.Success(category));
    }

    // ==================================================================
    // ADMIN APIS (Dành cho Quản trị viên - Yêu cầu quyền hạn)
    // Base Route: /api/admin/categories (Sử dụng Absolute Route với dấu / ở đầu)
    // ==================================================================

    /// <summary>
    /// (Admin) Lấy thông tin chi tiết một danh mục theo ID.
    /// </summary>
    [HttpGet("/api/admin/categories/{id:guid}")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCategoryById(Guid id)
    {
        var category = await Mediator.Send(new GetCategoryByIdQuery { Id = id });
        return Ok(ApiResponse<CategoryDto>.Success(category));
    }
    
    /// <summary>
    /// (Admin) Lấy danh sách danh mục có phân trang, tìm kiếm và sắp xếp (Quản lý dạng bảng).
    /// </summary>
    [HttpGet("/api/admin/categories/paging")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CategoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategoriesPaging(
        [FromQuery] string? keyword,
        [FromQuery] string? sortColumn,
        [FromQuery] string? sortOrder,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int? pageSize = 10)
    {
        var query = new GetCategoriesWithPaginationQuery
        {
            Keyword = keyword,
            SortColumn = sortColumn,
            SortOrder = sortOrder,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var pagedResult = await Mediator.Send(query);
        return Ok(ApiResponse<PagedResult<CategoryDto>>.Success(pagedResult, "Lấy danh sách danh mục thành công."));
    }

    /// <summary>
    /// (Admin) Lấy TẤT CẢ danh mục (Phẳng, không phân trang). 
    /// Dùng cho Dropdown chọn "Danh mục cha" trong trang Admin.
    /// </summary>
    [HttpGet("/api/admin/categories/all")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<List<CategoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCategoriesForDropdown()
    {
        var categories = await Mediator.Send(new GetAllCategoriesQuery());
        return Ok(ApiResponse<List<CategoryDto>>.Success(categories, "Lấy tất cả danh mục thành công."));
    }

    /// <summary>
    /// (Admin) Tạo mới một danh mục.
    /// </summary>
    [HttpPost("/api/admin/categories")]
    [Authorize(Policy = Permissions.Products.Create)]
    [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryCommand command)
    {
        var categoryDto = await Mediator.Send(command);
        
        var response = ApiResponse<CategoryDto>.Success(categoryDto, "Tạo danh mục thành công.");
        
        return CreatedAtAction(nameof(GetCategoryById), new { id = categoryDto.Id }, response);
    }

    /// <summary>
    /// (Admin) Cập nhật thông tin một danh mục.
    /// </summary>
    [HttpPut("/api/admin/categories/{id:guid}")]
    [Authorize(Policy = Permissions.Products.Edit)]
    [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] CreateUpdateCategoryRequest request)
    {
        var command = new UpdateCategoryCommand
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            ParentId = request.ParentId,
            IsPublished = request.IsPublished,
            DisplayOrder = request.DisplayOrder
        };

        var categoryDto = await Mediator.Send(command);
        
        return Ok(ApiResponse<CategoryDto>.Success(categoryDto, "Cập nhật danh mục thành công."));
    }

    /// <summary>
    /// (Admin) Xóa (ẩn) một danh mục.
    /// </summary>
    [HttpDelete("/api/admin/categories/{id:guid}")]
    [Authorize(Policy = Permissions.Products.Delete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCategory(Guid id)
    {
        await Mediator.Send(new DeleteCategoryCommand { Id = id });
        
        return Ok(ApiResponse.Success("Xóa danh mục thành công."));
    }
}