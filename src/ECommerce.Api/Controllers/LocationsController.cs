using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

/// <summary>
/// API lấy dữ liệu địa giới hành chính từ GHN
/// </summary>
[ApiController]
[Route("api/locations")]
public class LocationsController(IGhnLocationService locationService) : ControllerBase
{
    /// <summary>
    /// Lấy danh sách tỉnh/thành phố
    /// </summary>
    /// <returns>Danh sách tỉnh/thành phố với mã GHN</returns>
    [HttpGet("provinces")]
    public async Task<IActionResult> GetProvinces()
    {
        var provinces = await locationService.GetProvincesAsync();
        return Ok(ApiResponse<List<GhnProvince>>.Success(provinces));
    }

    /// <summary>
    /// Lấy danh sách quận/huyện theo tỉnh
    /// </summary>
    /// <param name="provinceId">ID tỉnh/thành phố từ GHN</param>
    /// <returns>Danh sách quận/huyện</returns>
    [HttpGet("districts")]
    public async Task<IActionResult> GetDistricts([FromQuery] int provinceId)
    {
        if (provinceId <= 0)
        {
            return BadRequest(ApiResponse.Fail("Vui lòng cung cấp provinceId hợp lệ.", ErrorCodes.BadRequest));
        }

        var districts = await locationService.GetDistrictsAsync(provinceId);
        return Ok(ApiResponse<List<GhnDistrict>>.Success(districts));
    }

    /// <summary>
    /// Lấy danh sách phường/xã theo quận
    /// </summary>
    /// <param name="districtId">ID quận/huyện từ GHN</param>
    /// <returns>Danh sách phường/xã</returns>
    [HttpGet("wards")]
    public async Task<IActionResult> GetWards([FromQuery] int districtId)
    {
        if (districtId <= 0)
        {
            return BadRequest(ApiResponse.Fail("Vui lòng cung cấp districtId hợp lệ.", ErrorCodes.BadRequest));
        }

        var wards = await locationService.GetWardsAsync(districtId);
        return Ok(ApiResponse<List<GhnWard>>.Success(wards));
    }
}

