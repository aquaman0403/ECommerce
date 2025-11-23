using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Categories.Commands.CreateCategory;
using ECommerce.Application.Features.Categories.Commands.UpdateCategory;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<AppUser, UserDto>();
        CreateMap<AppRole, RoleDto>();

        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryCommand, Category>();
        CreateMap<UpdateCategoryCommand, Category>();

        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.Skus, opt => opt.MapFrom(src => src.Skus));

        CreateMap<Sku, SkuDto>()
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src =>
                src.SkuValues.OrderBy(sv => sv.AttributeValue.Attribute.DisplayOrder)));

        CreateMap<SkuValue, SkuAttributeDto>()
            .ForMember(dest => dest.Label, opt => opt.MapFrom(src => src.AttributeValue.Attribute.Label))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.AttributeValue.Value))
            .ForMember(dest => dest.ColorCode, opt => opt.MapFrom(src => src.AttributeValue.ColorCode))
            .ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.AttributeValue.DisplayOrder));
    }
}