using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.BuyNow;

public class BuyNowCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ICurrentUserService currentUserService,
    IShippingCalculator shippingCalculator,
    ICouponService couponService)
    : IRequestHandler<BuyNowCommand, OrderDto>
{
    public async Task<OrderDto> Handle(BuyNowCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId 
            ?? throw new UnauthorizedException("Vui lòng đăng nhập");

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

        // 3. Tính giá
        var price = sku.SalePrice ?? sku.Price;
        var subtotal = price * request.Quantity;
        var totalWeight = sku.Weight * request.Quantity;

        // 4. Tính phí ship (sử dụng shared service)
        var shippingFee = await shippingCalculator.CalculateAsync(address, totalWeight, subtotal);

        // 5. Xử lý coupon
        decimal couponDiscount = 0;
        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var result = await couponService.ValidateAndCalculateAsync(request.CouponCode, subtotal, userId);
            if (!result.IsValid)
                throw new BadRequestException(result.ErrorMessage ?? "Mã giảm giá không hợp lệ.");

            couponDiscount = result.DiscountAmount;
            if (result.Coupon != null)
            {
                result.Coupon.UsedCount++;
                unitOfWork.Coupons.Update(result.Coupon);
            }
        }

        // 6. Tạo order
        var order = new Order
        {
            UserId = userId,
            OrderNumber = await unitOfWork.Orders.GenerateOrderNumberAsync(),
            Subtotal = subtotal,
            ShippingFee = shippingFee,
            CouponCode = request.CouponCode?.ToUpper(),
            CouponDiscountAmount = couponDiscount,
            TotalAmount = subtotal + shippingFee - couponDiscount,
            Notes = request.Notes,
            ShippingRecipientName = address.RecipientName,
            ShippingPhoneNumber = address.PhoneNumber,
            ShippingProvince = address.Province,
            ShippingDistrict = address.District,
            ShippingWard = address.Ward,
            ShippingAddressLine = address.AddressLine,
            OrderItems =
            [
                new()
                {
                    SkuId = sku.Id,
                    ProductName = sku.Product?.Name ?? "Unknown",
                    SkuCode = sku.SkuCode,
                    ImageUrl = sku.ImageUrl,
                    Price = price,
                    Quantity = request.Quantity
                }
            ]
        };

        await unitOfWork.Orders.AddAsync(order);
        sku.Quantity -= request.Quantity;
        unitOfWork.Skus.Update(sku);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<OrderDto>(order);
    }
}