using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Settings;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.Application.Features.Orders.Commands.BuyNow;

public class BuyNowCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ICurrentUserService currentUserService,
    IGhnShippingService shippingService,
    IOptions<GhnSettings> ghnSettings)
    : IRequestHandler<BuyNowCommand, OrderDto>
{
    private readonly GhnSettings _ghnSettings = ghnSettings.Value;

    public async Task<OrderDto> Handle(BuyNowCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập");

        // 1. Lấy SKU với Product
        var sku = await unitOfWork.Skus.GetSkuWithProductAsync(request.SkuId)
                  ?? throw new NotFoundException(nameof(Sku), request.SkuId);

        if (sku.IsDeleted)
            throw new BadRequestException("Sản phẩm không tồn tại");

        if (sku.Quantity < request.Quantity)
            throw new BadRequestException($"Còn lại: {sku.Quantity}");

        // 2. Lấy địa chỉ
        var address = await unitOfWork.Addresses.GetByIntIdAsync(request.AddressId)
                      ?? throw new NotFoundException(nameof(Address), request.AddressId);

        if (address.UserId != userId)
            throw new UnauthorizedException("Địa chỉ không hợp lệ.");

        if (address.GhnDistrictId == null || string.IsNullOrEmpty(address.GhnWardCode))
            throw new BadRequestException("Địa chỉ chưa có thông tin vận chuyển GHN.");

        // 3. Tính giá
        var price = sku.SalePrice ?? sku.Price;
        var subtotal = price * request.Quantity;
        var totalWeight = sku.Weight * request.Quantity;

        // 4. Tính phí ship từ GHN
        var shippingFee = await CalculateShippingFeeAsync(address, totalWeight, subtotal);

        // 5. Tạo order
        var order = new Order
        {
            UserId = userId,
            OrderNumber = await unitOfWork.Orders.GenerateOrderNumberAsync(),
            Subtotal = subtotal,
            ShippingFee = shippingFee,
            CouponCode = request.CouponCode,
            TotalAmount = subtotal + shippingFee,
            Notes = request.Notes,
            ShippingRecipientName = address.RecipientName,
            ShippingPhoneNumber = address.PhoneNumber,
            ShippingProvince = address.Province,
            ShippingDistrict = address.District,
            ShippingWard = address.Ward,
            ShippingAddressLine = address.AddressLine,
            OrderItems = new List<OrderItem>
            {
                new()
                {
                    SkuId = sku.Id,
                    ProductName = sku.Product?.Name ?? "Unknown",
                    SkuCode = sku.SkuCode,
                    ImageUrl = sku.ImageUrl,
                    Price = price,
                    Quantity = request.Quantity
                }
            }
        };

        await unitOfWork.Orders.AddAsync(order);
        sku.Quantity -= request.Quantity;
        unitOfWork.Skus.Update(sku);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<OrderDto>(order);
    }

    private async Task<decimal> CalculateShippingFeeAsync(Address address, int weight, decimal insuranceValue)
    {
        var request = new ShippingFeeRequest
        {
            FromDistrictId = _ghnSettings.ShopDistrictId,
            FromWardCode = _ghnSettings.ShopWardCode,
            ToDistrictId = address.GhnDistrictId!.Value,
            ToWardCode = address.GhnWardCode!,
            Weight = weight > 0 ? weight : 200,
            InsuranceValue = (int)insuranceValue,
            ServiceTypeId = _ghnSettings.DefaultServiceTypeId
        };

        var result = await shippingService.CalculateFeeAsync(request);

        return !result.Success
            ? throw new BadRequestException($"Không thể tính phí ship: {result.ErrorMessage}")
            : result.TotalFee;
    }
}