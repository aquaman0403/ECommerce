using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Brands.Queries.GetAllBrands;

public class GetAllBrandsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetAllBrandsQuery, List<BrandDto>>
{
    public async Task<List<BrandDto>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
    {
        var listBrandsRaw = await unitOfWork.Brands.GetAllAsync();
        var listBrands = listBrandsRaw.Where(b => b.IsPublished).ToList();
        return mapper.Map<List<BrandDto>>(listBrands);
    }
}