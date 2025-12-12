using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Common.Settings;
using ECommerce.Domain.Common;
using ECommerce.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Controllers;

/// <summary>
/// API tính phí vận chuyển
/// </summary>
[ApiController]
[Route("api/shipping")]
[Authorize]
public class ShippingController(
    IGhnShippingService shippingService,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IOptions<GhnSettings> ghnSettings) : ControllerBase
{
    private readonly GhnSettings _ghnSettings = ghnSettings.Value;

    /// <summary>
    /// Tính phí ship cho giỏ hàng hiện tại dựa trên địa chỉ đã chọn
    /// </summary>
    /// <param name="addressId">ID địa chỉ giao hàng</param>
    /// <returns>Phí ship và thông tin chi tiết</returns>
    [HttpGet("calculate-fee")]
    public async Task<IActionResult> CalculateFee([FromQuery] int addressId, [FromQuery] List<Guid>? skuIds = null)
    {
        var userId = currentUserService.UserId;
        if (userId == null)
            return Unauthorized(ApiResponse.Fail("Vui lòng đăng nhập.", ErrorCodes.Unauthorized));

        // 1. Lấy địa chỉ
        var address = await unitOfWork.Addresses.GetByIntIdAsync(addressId);
        if (address == null || address.UserId != userId)
            return NotFound(ApiResponse.Fail("Không tìm thấy địa chỉ.", ErrorCodes.NotFound));

        if (address.GhnDistrictId == null || string.IsNullOrEmpty(address.GhnWardCode))
            return BadRequest(ApiResponse.Fail("Địa chỉ chưa có thông tin GHN.", ErrorCodes.BadRequest));

        // 2. Lấy giỏ hàng
        var cart = await unitOfWork.Carts.GetCartByUserIdAsync(userId.Value);
        if (cart == null || cart.Items.Count == 0)
            return BadRequest(ApiResponse.Fail("Giỏ hàng trống.", ErrorCodes.BadRequest));

        // 3. Tính tổng weight và value
        var totalWeight = 0;
        var totalValue = 0m;

        var selectedItems = cart.Items.ToList();
        if (skuIds is { Count: > 0 })
        {
            selectedItems = cart.Items.Where(i => skuIds.Contains(i.SkuId)).ToList();
        }
        
        foreach (var item in selectedItems)
        {
            var sku = await unitOfWork.Skus.GetByIdAsync(item.SkuId);
            if (sku == null) continue;
            totalWeight += sku.Weight * item.Quantity;
            totalValue += (sku.SalePrice ?? sku.Price) * item.Quantity;
        }

        // 4. Gọi GHN API tính phí
        var request = new ShippingFeeRequest
        {
            FromDistrictId = _ghnSettings.ShopDistrictId,
            FromWardCode = _ghnSettings.ShopWardCode,
            ToDistrictId = address.GhnDistrictId.Value,
            ToWardCode = address.GhnWardCode,
            Weight = totalWeight > 0 ? totalWeight : 200, // Minimum 200g
            InsuranceValue = (int)totalValue,
            ServiceTypeId = _ghnSettings.DefaultServiceTypeId
        };

        var result = await shippingService.CalculateFeeAsync(request);

        if (!result.Success)
            return BadRequest(ApiResponse.Fail(result.ErrorMessage ?? "Không thể tính phí ship.", ErrorCodes.Failure));

        return Ok(ApiResponse<CalculateShippingFeeResponse>.Success(new CalculateShippingFeeResponse
        {
            ShippingFee = result.TotalFee,
            ServiceFee = result.ServiceFee,
            InsuranceFee = result.InsuranceFee,
            TotalWeight = totalWeight,
            CartValue = totalValue
        }, "Tính phí ship thành công."));
    }

    /// <summary>
    /// Tính phí ship cho Buy Now (không cần giỏ hàng)
    /// </summary>
    /// <param name="skuId">SKU ID</param>
    /// <param name="quantity">Số lượng</param>
    /// <param name="addressId">ID địa chỉ giao hàng</param>
    [HttpGet("calculate-fee-direct")]
    public async Task<IActionResult> CalculateFeeDirect(
        [FromQuery] Guid skuId,
        [FromQuery] int quantity,
        [FromQuery] int addressId)
    {
        var userId = currentUserService.UserId;
        if (userId == null)
            return Unauthorized(ApiResponse.Fail("Vui lòng đăng nhập.", ErrorCodes.Unauthorized));

        if (quantity <= 0)
            return BadRequest(ApiResponse.Fail("Số lượng phải lớn hơn 0.", ErrorCodes.BadRequest));

        // 1. Lấy SKU
        var sku = await unitOfWork.Skus.GetByIdAsync(skuId);
        if (sku == null)
            return NotFound(ApiResponse.Fail("Không tìm thấy sản phẩm.", ErrorCodes.NotFound));

        // 2. Lấy địa chỉ
        var address = await unitOfWork.Addresses.GetByIntIdAsync(addressId);
        if (address == null || address.UserId != userId)
            return NotFound(ApiResponse.Fail("Không tìm thấy địa chỉ.", ErrorCodes.NotFound));

        if (address.GhnDistrictId == null || string.IsNullOrEmpty(address.GhnWardCode))
            return BadRequest(ApiResponse.Fail("Địa chỉ chưa có thông tin GHN.", ErrorCodes.BadRequest));

        // 3. Tính weight và value
        var totalWeight = sku.Weight * quantity;
        var totalValue = (sku.SalePrice ?? sku.Price) * quantity;

        // 4. Gọi GHN API
        var request = new ShippingFeeRequest
        {
            FromDistrictId = _ghnSettings.ShopDistrictId,
            FromWardCode = _ghnSettings.ShopWardCode,
            ToDistrictId = address.GhnDistrictId.Value,
            ToWardCode = address.GhnWardCode,
            Weight = totalWeight > 0 ? totalWeight : 200,
            InsuranceValue = (int)totalValue,
            ServiceTypeId = _ghnSettings.DefaultServiceTypeId
        };

        var result = await shippingService.CalculateFeeAsync(request);

        if (!result.Success)
            return BadRequest(ApiResponse.Fail(result.ErrorMessage ?? "Không thể tính phí ship.", ErrorCodes.Failure));

        return Ok(ApiResponse<CalculateShippingFeeResponse>.Success(new CalculateShippingFeeResponse
        {
            ShippingFee = result.TotalFee,
            ServiceFee = result.ServiceFee,
            InsuranceFee = result.InsuranceFee,
            TotalWeight = totalWeight,
            CartValue = totalValue
        }, "Tính phí ship thành công."));
    }

    /// <summary>
    /// Lấy danh sách dịch vụ vận chuyển có sẵn cho địa chỉ
    /// </summary>
    [HttpGet("services")]
    public async Task<IActionResult> GetAvailableServices([FromQuery] int toDistrictId)
    {
        if (toDistrictId <= 0)
            return BadRequest(ApiResponse.Fail("Vui lòng cung cấp toDistrictId.", ErrorCodes.BadRequest));

        var services = await shippingService.GetAvailableServicesAsync(
            _ghnSettings.ShopDistrictId, toDistrictId);

        return Ok(ApiResponse<List<ShippingServiceOption>>.Success(services));
    }
}

/// <summary>
/// Response tính phí ship
/// </summary>
public class CalculateShippingFeeResponse
{
    /// <summary>
    /// Tổng phí ship (VND)
    /// </summary>
    public int ShippingFee { get; set; }
    
    /// <summary>
    /// Phí dịch vụ
    /// </summary>
    public int ServiceFee { get; set; }
    
    /// <summary>
    /// Phí bảo hiểm
    /// </summary>
    public int InsuranceFee { get; set; }
    
    /// <summary>
    /// Tổng cân nặng (gram)
    /// </summary>
    public int TotalWeight { get; set; }
    
    /// <summary>
    /// Giá trị giỏ hàng (VND)
    /// </summary>
    public decimal CartValue { get; set; }
}
