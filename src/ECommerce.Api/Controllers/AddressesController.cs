using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Addresses.Commands.CreateAddress;
using ECommerce.Application.Features.Addresses.Commands.DeleteAddress;
using ECommerce.Application.Features.Addresses.Commands.SetDefaultAddress;
using ECommerce.Application.Features.Addresses.Commands.UpdateAddress;
using ECommerce.Application.Features.Addresses.Queries.GetAddressById;
using ECommerce.Application.Features.Addresses.Queries.GetUserAddresses;
using ECommerce.Application.Features.Addresses.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

/// <summary>
/// API quản lý địa chỉ giao hàng của người dùng
/// </summary>
[ApiController]
[Route("api/addresses")]
[Authorize]
public class AddressesController : ApiControllerBase
{
    /// <summary>
    /// Lấy danh sách tất cả địa chỉ của user hiện tại
    /// </summary>
    /// <returns>Danh sách địa chỉ, sắp xếp theo địa chỉ mặc định trước</returns>
    [HttpGet]
    public async Task<IActionResult> GetMyAddresses()
    {
        var addresses = await Mediator.Send(new GetUserAddressesQuery());
        return Ok(ApiResponse<List<AddressDto>>.Success(addresses));
    }

    /// <summary>
    /// Lấy chi tiết địa chỉ theo ID
    /// </summary>
    /// <param name="id">ID của địa chỉ</param>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAddressById(int id)
    {
        var address = await Mediator.Send(new GetAddressByIdQuery { Id = id });
        return Ok(ApiResponse<AddressDto>.Success(address));
    }

    /// <summary>
    /// Tạo địa chỉ mới
    /// </summary>
    /// <param name="command">Thông tin địa chỉ</param>
    [HttpPost]
    public async Task<IActionResult> CreateAddress([FromBody] CreateAddressCommand command)
    {
        var address = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetAddressById), new { id = address.Id },
            ApiResponse<AddressDto>.Success(address, "Tạo địa chỉ thành công."));
    }

    /// <summary>
    /// Cập nhật địa chỉ
    /// </summary>
    /// <param name="id">ID của địa chỉ</param>
    /// <param name="request">Thông tin cập nhật</param>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAddress(int id, [FromBody] CreateUpdateAddressRequest request)
    {
        var command = new UpdateAddressCommand
        {
            Id = id,
            Title = request.Title,
            RecipientName = request.RecipientName,
            PhoneNumber = request.PhoneNumber,
            Province = request.Province,
            District = request.District,
            Ward = request.Ward,
            AddressLine = request.AddressLine,
            PostalCode = request.PostalCode,
            IsDefault = request.IsDefault,
            GhnProvinceId = request.GhnProvinceId,
            GhnDistrictId = request.GhnDistrictId,
            GhnWardCode = request.GhnWardCode
        };

        var address = await Mediator.Send(command);
        return Ok(ApiResponse<AddressDto>.Success(address, "Cập nhật địa chỉ thành công."));
    }

    /// <summary>
    /// Xóa địa chỉ
    /// </summary>
    /// <param name="id">ID của địa chỉ</param>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        await Mediator.Send(new DeleteAddressCommand { Id = id });
        return Ok(ApiResponse.Success("Xóa địa chỉ thành công."));
    }

    /// <summary>
    /// Đặt địa chỉ làm mặc định
    /// </summary>
    /// <param name="id">ID của địa chỉ</param>
    [HttpPut("{id:int}/default")]
    public async Task<IActionResult> SetDefaultAddress(int id)
    {
        var address = await Mediator.Send(new SetDefaultAddressCommand { Id = id });
        return Ok(ApiResponse<AddressDto>.Success(address, "Đã đặt làm địa chỉ mặc định."));
    }
}
