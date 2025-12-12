using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Settings;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler(
    IUnitOfWork unitOfWork, 
    IMapper mapper, 
    ICurrentUserService currentUserService,
    IGhnShippingService shippingService,
    IOptions<GhnSettings> ghnSettings)
    : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly GhnSettings _ghnSettings = ghnSettings.Value;
    
    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập để đặt hàng");
        
        // 1. Lấy cart
        var cart = await unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null || cart.Items.Count == 0)
            throw new BadRequestException("Giỏ hàng trống.");
        
        // 2. Lấy địa chỉ
        var address = await unitOfWork.Addresses.GetByIntIdAsync(request.AddressId)
            ?? throw new NotFoundException(nameof(Address), request.AddressId);
        if (address.UserId != userId)
            throw new UnauthorizedException("Địa chỉ không hợp lệ");
        
        if (address.GhnDistrictId == null || string.IsNullOrEmpty(address.GhnWardCode))
            throw new BadRequestException("Địa chỉ chưa có thông tin vận chuyển GHN.");
        
        // 3. Lọc items được chọn
        var selectedItems = cart.Items.ToList();
        if (request.SkuIds?.Count > 0)
        {
            selectedItems = cart.Items.Where(i => request.SkuIds.Contains(i.SkuId)).ToList();
            if (selectedItems.Count == 0)
                throw new BadRequestException("Không tìm thấy sản phẩm đã chọn");
        }
        
        // 4. Tính toán và validate stock
        decimal subtotal = 0;
        int totalWeight = 0;
        var orderItems = new List<OrderItem>();
        var purchasedSkuIds = new List<Guid>();

        foreach (var cartItem in selectedItems)
        {
            var sku = await unitOfWork.Skus.GetSkuWithProductAsync(cartItem.SkuId)
                ?? throw new NotFoundException(nameof(Sku), cartItem.SkuId);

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
        
        // 5. Tính phí ship từ GHN
        var shippingFee = await CalculateShippingFeeAsync(address, totalWeight, subtotal);
        
        // 6. Tạo order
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
            OrderItems = orderItems
        };
        
        await unitOfWork.Orders.AddAsync(order);
        await unitOfWork.Carts.RemoveItemsBySkuIdsAsync(cart.Id, purchasedSkuIds);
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
        
        if (!result.Success)
            throw new BadRequestException($"Không thể tính phí ship: {result.ErrorMessage}");
        
        return result.TotalFee;
    }
}