using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Administration.Roles.Commands.UpdateUserRoles;
using ECommerce.Application.Features.Administration.Users.Commands.DeleteUser;
using ECommerce.Application.Features.Administration.Users.Commands.ToggleUserActiveStatus;
using ECommerce.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/users/{id:guid}")]
[Authorize(Permissions.Administration.ManageUsers)]
public class UserController(ISender mediator) : ControllerBase
{
    [HttpPut("toggle-active")]
    public async Task<IActionResult> ToggleUserActiveStatus(Guid id)
    {
        var newStatus = await mediator.Send(new ToggleUserActiveStatusCommand { UserId = id });
        return Ok(ApiResponse<bool>.Success(newStatus,
            newStatus ? "Kích hoạt người dùng thành công" : "Vô hiệu hóa người dùng thành công."));
    }

    [HttpPut("roles")]
    public async Task<IActionResult> UpdateUserRoles(Guid id, [FromBody] List<string> roles)
    {
        var command = new UpdateUserRolesCommand
        {
            UserId = id,
            Roles = roles
        };

        await mediator.Send(command);
        return Ok(ApiResponse.Success("Cập nhật vai trò người dùng thành công."));
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        await mediator.Send(new DeleteUserCommand { UserId = id });
        return Ok(ApiResponse.Success("Xoá người dùng thành công"));
    }
}