using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Attributes.Commands.CreateAttribute;
using ECommerce.Application.Features.AttributeValues.Commands.CreateAttributeValue;
using ECommerce.Application.Features.Brands.Commands.CreateBrand;
using ECommerce.Application.Features.Brands.Commands.UpdateBrand;
using ECommerce.Application.Features.Categories.Commands.CreateCategory;
using ECommerce.Application.Features.Categories.Commands.UpdateCategory;
using ECommerce.Application.Features.Products.Commands.CreateProduct;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<AppUser, UserDto>();
        CreateMap<AppRole, RoleDto>();

        CreateMap<Brand, BrandDto>();
        CreateMap<CreateBrandCommand, Brand>();
        CreateMap<UpdateBrandCommand, Brand>();
        
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryCommand, Category>();
        CreateMap<UpdateCategoryCommand, Category>();

        CreateMap<Domain.Entities.Attribute, AttributeDto>()
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.AttributeValues));
        CreateMap<CreateAttributeCommand, Domain.Entities.Attribute>();
        CreateMap<AttributeValue, AttributeValueDto>();
        CreateMap<CreateAttributeValueCommand, AttributeValue>();

        CreateMap<CreateProductCommand, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Skus, opt => opt.Ignore());
        CreateMap<CreateProductSkuRequest, Sku>()
            .ForMember(dest => dest.SkuValues,
                opt => opt.MapFrom(src => src.AttributeValueIds.Select(id => new SkuValue { AttributeValueId = id })));
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.Skus, opt => opt.MapFrom(src => src.Skus));

        CreateMap<Sku, SkuDto>()
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src =>
                src.SkuValues.OrderBy(sv => sv.AttributeValue.Attribute.DisplayOrder)));
        CreateMap<SkuValue, SkuAttributeDto>()
            .ForMember(dest => dest.AttributeId, opt => opt.MapFrom(src => src.AttributeValue.Attribute.Id))
            .ForMember(dest => dest.AttributeName, opt => opt.MapFrom(src => src.AttributeValue.Attribute.Label))
            .ForMember(dest => dest.AttributeCode, opt => opt.MapFrom(src => src.AttributeValue.Attribute.Code))
            .ForMember(dest => dest.ValueId, opt => opt.MapFrom(src => src.AttributeValueId))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.AttributeValue.Value))
            .ForMember(dest => dest.ColorCode, opt => opt.MapFrom(src => src.AttributeValue.ColorCode));
    }
}