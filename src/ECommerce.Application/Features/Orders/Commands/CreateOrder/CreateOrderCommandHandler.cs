using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ICurrentUserService currentUserService,
    IShippingCalculator shippingCalculator,
    ICouponService couponService)
    : IRequestHandler<CreateOrderCommand, OrderDto>
{
    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId 
            ?? throw new UnauthorizedException("Vui lòng đăng nhập để đặt hàng");

        // 1. Lấy cart
        var cart = await unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null || cart.Items.Count == 0)
            throw new BadRequestException("Giỏ hàng trống.");

        // 2. Lấy địa chỉ
        var address = await unitOfWork.Addresses.GetByIntIdAsync(request.AddressId)
            ?? throw new NotFoundException(nameof(Address), request.AddressId);
        
        if (address.UserId != userId)
            throw new UnauthorizedException("Địa chỉ không hợp lệ");

        // 3. Lọc items được chọn
        var selectedItems = cart.Items.ToList();
        if (request.SkuIds?.Count > 0)
        {
            selectedItems = cart.Items.Where(i => request.SkuIds.Contains(i.SkuId)).ToList();
            if (selectedItems.Count == 0)
                throw new BadRequestException("Không tìm thấy sản phẩm đã chọn");
        }

        // 4. Batch load tất cả SKUs (1 query thay vì N queries)
        var skuIds = selectedItems.Select(i => i.SkuId).ToList();
        var skus = await unitOfWork.Skus.GetSkusWithProductByIdsAsync(skuIds);
        var skuDict = skus.ToDictionary(s => s.Id);

        // 5. Tính toán và validate stock
        decimal subtotal = 0;
        int totalWeight = 0;
        var orderItems = new List<OrderItem>();
        var purchasedSkuIds = new List<Guid>();

        foreach (var cartItem in selectedItems)
        {
            if (!skuDict.TryGetValue(cartItem.SkuId, out var sku))
                throw new NotFoundException(nameof(Sku), cartItem.SkuId);

            if (sku.Quantity < cartItem.Quantity)
                throw new BadRequestException($"{sku.SkuCode} không đủ số lượng.");

            var price = sku.SalePrice ?? sku.Price;
            subtotal += price * cartItem.Quantity;
            totalWeight += sku.Weight * cartItem.Quantity;

            orderItems.Add(new OrderItem
            {
                SkuId = sku.Id,
                ProductName = sku.Product?.Name ?? "Unknown",
                SkuCode = sku.SkuCode,
                ImageUrl = sku.ImageUrl,
                Price = price,
                Quantity = cartItem.Quantity
            });

            sku.Quantity -= cartItem.Quantity;
            unitOfWork.Skus.Update(sku);
            purchasedSkuIds.Add(sku.Id);
        }

        // 6. Tính phí ship (sử dụng shared service)
        var shippingFee = await shippingCalculator.CalculateAsync(address, totalWeight, subtotal);

        // 7. Xử lý coupon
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

        // 8. Tạo order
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
            OrderItems = orderItems
        };

        await unitOfWork.Orders.AddAsync(order);
        await unitOfWork.Carts.RemoveItemsBySkuIdsAsync(cart.Id, purchasedSkuIds);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<OrderDto>(order);
    }
}