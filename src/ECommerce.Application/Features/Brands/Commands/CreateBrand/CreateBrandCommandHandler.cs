using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.Utils;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Commands.CreateBrand;

public class CreateBrandCommandHandler(IUnitOfWork unitOfWork, IMapper mapper) 
    : IRequestHandler<CreateBrandCommand, BrandDto>
{
    public async Task<BrandDto> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        var baseSlug = UrlSlugger.GenerateSlug(request.Name);
        var finalSlug = baseSlug;
        var cnt = 1;
        while (await unitOfWork.Brands.GetQueryable().AnyAsync(c => c.Slug == finalSlug, cancellationToken: cancellationToken))
        {
            finalSlug = $"{baseSlug}-{cnt}";
            cnt++;
        }

        var brand = mapper.Map<Brand>(request);
        brand.Slug = finalSlug;

        await unitOfWork.Brands.AddAsync(brand);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<BrandDto>(brand);
    }
}