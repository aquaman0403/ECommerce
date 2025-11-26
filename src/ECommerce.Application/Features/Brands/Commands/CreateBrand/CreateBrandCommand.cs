using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Brands.Shared;
using MediatR;

namespace ECommerce.Application.Features.Brands.Commands.CreateBrand;

public class CreateBrandCommand : CreateUpdateBrandRequest, IRequest<BrandDto>
{
}