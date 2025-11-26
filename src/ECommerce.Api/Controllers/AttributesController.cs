using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Attributes.Commands.CreateAttribute;
using ECommerce.Application.Features.Attributes.Commands.DeleteAttribute;
using ECommerce.Application.Features.Attributes.Commands.UpdateAttribute;
using ECommerce.Application.Features.Attributes.Queries.GetAllAttributes;
using ECommerce.Application.Features.Attributes.Queries.GetAttributeById;
using ECommerce.Application.Features.AttributeValues.Commands.CreateAttributeValue;
using ECommerce.Application.Features.AttributeValues.Commands.DeleteAttributeValue;
using ECommerce.Application.Features.AttributeValues.Commands.UpdateAttributeValue;
using ECommerce.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/attributes")]
public class AttributesController : ApiControllerBase
{
    // ==================================================================
    // ATTRIBUTE (CHA)
    // ==================================================================

    /// <summary>
    /// Lấy danh sách tất cả thuộc tính (kèm các giá trị con).
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<AttributeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAttributes()
    {
        var result = await Mediator.Send(new GetAllAttributesQuery());
        return Ok(ApiResponse<List<AttributeDto>>.Success(result));
    }

    /// <summary>
    /// Lấy chi tiết một thuộc tính.
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAttributeById(Guid id)
    {
        var result = await Mediator.Send(new GetAttributeByIdQuery { Id = id });
        return Ok(ApiResponse<AttributeDto>.Success(result));
    }

    /// <summary>
    /// (Admin) Tạo thuộc tính mới (Ví dụ: Kích cỡ).
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Permissions.Products.Create)]
    public async Task<IActionResult> CreateAttribute([FromBody] CreateAttributeCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetAttributeById), new { id = result.Id }, ApiResponse<AttributeDto>.Success(result, "Tạo thuộc tính thành công."));
    }

    /// <summary>
    /// (Admin) Cập nhật thuộc tính.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Edit)]
    public async Task<IActionResult> UpdateAttribute(Guid id, [FromBody] UpdateAttributeCommand command)
    {
        command.Id = id;
        var result = await Mediator.Send(command);
        return Ok(ApiResponse<AttributeDto>.Success(result, "Cập nhật thuộc tính thành công."));
    }

    /// <summary>
    /// (Admin) Xóa thuộc tính.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Delete)]
    public async Task<IActionResult> DeleteAttribute(Guid id)
    {
        await Mediator.Send(new DeleteAttributeCommand { Id = id });
        return Ok(ApiResponse.Success("Xóa thuộc tính thành công."));
    }

    // ==================================================================
    // ATTRIBUTE VALUE (CON)
    // ==================================================================

    /// <summary>
    /// (Admin) Thêm giá trị cho thuộc tính (Ví dụ: Thêm 'XL' vào 'Kích cỡ').
    /// </summary>
    [HttpPost("{attributeId:guid}/values")]
    [Authorize(Policy = Permissions.Products.Edit)]
    public async Task<IActionResult> CreateAttributeValue(Guid attributeId, [FromBody] CreateAttributeValueCommand command)
    {
        command.AttributeId = attributeId;
        var result = await Mediator.Send(command);
        return Ok(ApiResponse<AttributeValueDto>.Success(result, "Thêm giá trị thành công."));
    }

    /// <summary>
    /// (Admin) Cập nhật giá trị thuộc tính (Ví dụ: Sửa 'XL' thành '2XL', đổi mã màu).
    /// </summary>
    [HttpPut("values/{id:guid}")]
    [Authorize(Policy = Permissions.Products.Edit)]
    public async Task<IActionResult> UpdateAttributeValue(Guid id, [FromBody] UpdateAttributeValueCommand command)
    {
        command.Id = id;
        var result = await Mediator.Send(command);
        return Ok(ApiResponse<AttributeValueDto>.Success(result, "Cập nhật giá trị thành công."));
    }

    /// <summary>
    /// (Admin) Xóa giá trị thuộc tính.
    /// </summary>
    [HttpDelete("values/{id:guid}")]
    [Authorize(Policy = Permissions.Products.Delete)]
    public async Task<IActionResult> DeleteAttributeValue(Guid id)
    {
        await Mediator.Send(new DeleteAttributeValueCommand { Id = id });
        return Ok(ApiResponse.Success("Xóa giá trị thành công."));
    }
}