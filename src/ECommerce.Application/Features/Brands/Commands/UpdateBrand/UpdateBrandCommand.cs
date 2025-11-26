using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Brands.Shared;
using MediatR;

namespace ECommerce.Application.Features.Brands.Commands.UpdateBrand;

public class UpdateBrandCommand : CreateUpdateBrandRequest, IRequest<BrandDto>
{
    public Guid Id { get; set; }
}