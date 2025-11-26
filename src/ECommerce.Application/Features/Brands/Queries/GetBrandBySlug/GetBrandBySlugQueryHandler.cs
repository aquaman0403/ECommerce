using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Queries.GetBrandBySlug;

public class GetBrandBySlugQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetBrandBySlugQuery, BrandDto>
{
    public Task<BrandDto> Handle(GetBrandBySlugQuery request, CancellationToken cancellationToken)
    {
        var brand = unitOfWork.Brands.GetQueryable()
            .AsNoTracking()
            .FirstOrDefault(b => b.Slug == request.Slug);
        
        return brand is not { IsPublished: true }
            ? throw new NotFoundException(nameof(Brand), request.Slug)
            : Task.FromResult(mapper.Map<BrandDto>(brand));
    }
}