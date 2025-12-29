using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Features.Addresses.Commands.CreateAddress;
using ECommerce.Application.Features.Addresses.Commands.UpdateAddress;
using ECommerce.Application.Features.Attributes.Commands.CreateAttribute;
using ECommerce.Application.Features.AttributeValues.Commands.CreateAttributeValue;
using ECommerce.Application.Features.Brands.Commands.CreateBrand;
using ECommerce.Application.Features.Brands.Commands.UpdateBrand;
using ECommerce.Application.Features.Categories.Commands.CreateCategory;
using ECommerce.Application.Features.Categories.Commands.UpdateCategory;
using ECommerce.Application.Features.Coupons.Commands.CreateCoupon;
using ECommerce.Application.Features.Coupons.Commands.UpdateCoupon;
using ECommerce.Application.Features.Products.Commands.CreateProduct;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // 1. IDENTITY (User & Role)
        CreateMap<AppUser, UserDto>();
        CreateMap<AppRole, RoleDto>();
        
        // 2. CATALOG BASICS (Brand & Category)
        CreateMap<Brand, BrandDto>();
        CreateMap<CreateBrandCommand, Brand>();
        CreateMap<UpdateBrandCommand, Brand>();
        
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryCommand, Category>();
        CreateMap<UpdateCategoryCommand, Category>();
        
        // 3. ATTRIBUTES (Dynamic Properties)
        // Map Attribute và danh sách giá trị con (Values)
        CreateMap<Domain.Entities.Attribute, AttributeDto>()
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.AttributeValues));
        CreateMap<CreateAttributeCommand, Domain.Entities.Attribute>();

        // Map từng giá trị thuộc tính đơn lẻ
        CreateMap<AttributeValue, AttributeValueDto>();
        CreateMap<CreateAttributeValueCommand, AttributeValue>();
        
        // 4. PRODUCT & SKU (Complex Logic)
        // --- Write Side (Tạo mới) ---
        CreateMap<CreateProductCommand, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // Logic tạo SKU: Chuyển danh sách ID (AttributeValueIds) thành object SkuValue
        CreateMap<CreateProductSkuRequest, Sku>()
            .ForMember(dest => dest.SkuValues,
                opt => opt.MapFrom(src => src.AttributeValueIds.Select(id => new SkuValue { AttributeValueId = id })));

        // --- Read Side (Hiển thị) ---
        // Product DTO: Flatten tên Category
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.Skus, opt => opt.MapFrom(src => src.Skus));

        // Sku DTO: Sắp xếp các thuộc tính theo DisplayOrder
        CreateMap<Sku, SkuDto>()
            .ForMember(dest => dest.Attributes,
                opt => opt.MapFrom(src => src.SkuValues.OrderBy(sv => sv.AttributeValue.Attribute.DisplayOrder)));

        // Flattening SkuValue: Làm phẳng dữ liệu từ bảng trung gian để hiển thị gọn gàng
        CreateMap<SkuValue, SkuAttributeDto>()
            .ForMember(dest => dest.AttributeId, opt => opt.MapFrom(src => src.AttributeValue.Attribute.Id))
            .ForMember(dest => dest.AttributeName, opt => opt.MapFrom(src => src.AttributeValue.Attribute.Label))
            .ForMember(dest => dest.AttributeCode, opt => opt.MapFrom(src => src.AttributeValue.Attribute.Code))
            .ForMember(dest => dest.ValueId, opt => opt.MapFrom(src => src.AttributeValueId))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.AttributeValue.Value))
            .ForMember(dest => dest.ColorCode, opt => opt.MapFrom(src => src.AttributeValue.ColorCode));
        
        // 5. SHOPPING CART (Sales)
        CreateMap<CartItem, CartItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Sku.Product.Name))
            .ForMember(dest => dest.SkuCode, opt => opt.MapFrom(src => src.Sku.SkuCode))
            // Ưu tiên ảnh trong SKU, nếu không có thì lấy ảnh bìa Product
            .ForMember(dest => dest.ProductImage,
                opt => opt.MapFrom(src => src.Sku.ImageUrl ?? (src.Sku.Product.CoverImageUrl)))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Sku.Price))
            .ForMember(dest => dest.SalePrice, opt => opt.MapFrom(src => src.Sku.SalePrice))
            .ForMember(dest => dest.AttributesDescription, opt => opt.MapFrom(src => src.GetAttributesDescription()));

        CreateMap<Cart, CartDto>();
        
        // 6. COUPON
        CreateMap<Coupon, CouponDto>();
        CreateMap<CreateCouponCommand, Coupon>();
        CreateMap<UpdateCouponCommand, Coupon>();
        
        // 7. ADDRESS
        CreateMap<Address, AddressDto>();
        CreateMap<CreateAddressCommand, Address>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.Ignore());
        CreateMap<UpdateAddressCommand, Address>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.Ignore());
        
        // 8. ORDER
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems))
            .ForMember(dest => dest.ShippingFullAddress,
                opt => opt.MapFrom(src => $"{src.ShippingAddressLine}, {src.ShippingWard}, {(string.IsNullOrEmpty(src.ShippingDistrict) ? "" : src.ShippingDistrict + ", ")}{src.ShippingProvince}"));
        CreateMap<OrderItem, OrderItemDto>();
        
        // 9. WISHLISTITEM
        CreateMap<WishlistItem, WishlistItemDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product != null ? s.Product.Name : string.Empty))
            .ForMember(d => d.Slug, opt => opt.MapFrom(s => s.Product != null ? s.Product.Slug : string.Empty))
            .ForMember(d => d.CoverImageUrl, opt => opt.MapFrom(s => s.Product != null ? s.Product.CoverImageUrl : null))
            .ForMember(d => d.MinPrice, opt => opt.MapFrom(s => s.Product != null && s.Product.Skus.Any() ? s.Product.Skus.Min(sk => sk.Price) : 0))
            .ForMember(d => d.MinSalePrice, opt => opt.MapFrom(s => s.Product != null && s.Product.Skus.Any() ? s.Product.Skus.Min(sk => sk.SalePrice) : null))
            .ForMember(d => d.InStock, opt => opt.MapFrom(s => s.Product != null && s.Product.Skus.Any(sk => sk.Quantity > 0)))
            .ForMember(d => d.AddedAt, opt => opt.MapFrom(s => s.CreatedAt));

        // 10. REVIEW
        CreateMap<Review, ReviewDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product != null ? s.Product.Name : string.Empty))
            .ForMember(d => d.ProductSlug, opt => opt.MapFrom(s => s.Product != null ? s.Product.Slug : string.Empty))
            .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.User != null ? s.User.FirstName + " " + s.User.LastName : string.Empty))
            .ForMember(d => d.UserAvatar, opt => opt.MapFrom(s => s.User != null ? s.User.Avatar : null))
            .ForMember(d => d.ImageUrls, opt => opt.MapFrom(s =>
                string.IsNullOrEmpty(s.ImageUrls)
                    ? new List<string>()
                    : s.ImageUrls.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList()));
    }
}
