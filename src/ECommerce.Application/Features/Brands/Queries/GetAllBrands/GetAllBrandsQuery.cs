using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Brands.Queries.GetAllBrands;

public class GetAllBrandsQuery : IRequest<List<BrandDto>>
{
}