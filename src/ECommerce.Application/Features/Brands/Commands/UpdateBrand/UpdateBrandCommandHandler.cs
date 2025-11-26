using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.Utils;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Commands.UpdateBrand;

public class UpdateBrandCommandHandler(IUnitOfWork unitOfWork, IMapper mapper) 
    : IRequestHandler<UpdateBrandCommand, BrandDto>
{
    public async Task<BrandDto> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await unitOfWork.Brands.GetByIdAsync(request.Id);
        if (brand == null)
            throw new NotFoundException(nameof(Brand), request.Id);
        
        if (request.Name != brand.Name)
        {
            var baseSlug = UrlSlugger.GenerateSlug(request.Name);
            var finalSlug = baseSlug;
            var cnt = 1;
            while (await unitOfWork.Brands.GetQueryable().AnyAsync(c => c.Slug == finalSlug, cancellationToken: cancellationToken))
            {
                finalSlug = $"{baseSlug}-{cnt}";
                cnt++;
            }
            brand.Slug = finalSlug;
        }
        
        brand.Name = request.Name;
        brand.Description = request.Description;
        brand.LogoUrl = request.LogoUrl;
        brand.IsPublished = request.IsPublished;

        unitOfWork.Brands.Update(brand);
        await unitOfWork.CompleteAsync(cancellationToken);
        
        return mapper.Map<BrandDto>(brand);
    }
}