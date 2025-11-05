using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Administration.Roles.Commands.CreateRole;
using ECommerce.Application.Features.Administration.Roles.Commands.DeleteRole;
using ECommerce.Application.Features.Administration.Roles.Commands.UpdateRole;
using ECommerce.Application.Features.Administration.Roles.Commands.UpdateRolePermissions;
using ECommerce.Application.Features.Administration.Roles.Queries.GetRoleById;
using ECommerce.Application.Features.Administration.Roles.Queries.GetRolePermissions;
using ECommerce.Application.Features.Administration.Roles.Queries.GetRolesWithPagination;
using ECommerce.Application.Features.Administration.Roles.Shared;
using ECommerce.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize(Permissions.Administration.ManageRoles)]
public class RolesController(ISender mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRoleById(Guid id)
    {
        var roleDto = await mediator.Send(new GetRoleByIdQuery { Id = id });
        return Ok(ApiResponse<RoleDto>.Success(roleDto));
    }

    [HttpGet("paging")]
    public async Task<IActionResult> GetRolesPaging(
        [FromQuery] string? keyword,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetRolesWithPaginationQuery
        {
            Keyword = keyword,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var pagedResult = await mediator.Send(query);
        
        return Ok(ApiResponse<PagedResult<RoleDto>>.Success(pagedResult, "Lấy danh sách thành công"));
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command)
    {
        var role = await mediator.Send(command);
        var response = ApiResponse<RoleDto>.Success(role, "Tạo role mới thành công");
        return CreatedAtAction(nameof(GetRoleById), new { id = role.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] CreateUpdateRoleRequest request)
    {
        var command = new UpdateRoleCommand
        {
            Id = id,
            Name = request.Name,
            DisplayName = request.DisplayName
        };

        await mediator.Send(command);
        return Ok(ApiResponse<object>.Success(command, "Cập nhật thành công"));
    }

    [HttpGet("{roleId:guid}/permissions")]
    public async Task<ActionResult<PermissionDto>> GetAllRolePermissions(Guid roleId)
    {
        var permissionDto = await mediator.Send(new GetRolePermissionsQuery { RoleId = roleId });
        return Ok(ApiResponse<PermissionDto>.Success(permissionDto));
    }

    [HttpPut("{roleId:guid}/permissions")]
    public async Task<IActionResult> SavePermissions(Guid roleId, [FromBody] UpdateRolePermissionsRequest request)
    {
        var command = new UpdateRolePermissionsCommand
        {
            RoleId = roleId,
            RoleClaims = request.RoleClaims
        };
        await mediator.Send(command);
        return Ok(ApiResponse.Success("Cập nhật quyền hạn thành công."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRole(Guid id)
    {
        await mediator.Send(new DeleteRoleCommand { Id = id });
        return Ok($"Xoá role {id} thành công");
    }
}