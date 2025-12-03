using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.Utils;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Products.GetByIdAsync(request.Id);
        if (product == null)
            throw new NotFoundException(nameof(Product), request.Id);

        if (product.Name != request.Name)
        {
            var baseSlug = UrlSlugger.GenerateSlug(request.Name);
            var finalSlug = baseSlug;
            var cnt = 1;

            while (await unitOfWork.Products.GetQueryable()
                       .AnyAsync(p => p.Slug == finalSlug, cancellationToken: cancellationToken))
            {
                finalSlug = $"{baseSlug}-{cnt}";
                cnt++;
            }

            product.Slug = finalSlug;
        }
        
        product.Name = request.Name;
        product.ShortDescription = request.ShortDescription;
        product.LongDescription = request.LongDescription;
        product.Summary = request.Summary ?? string.Empty;
        product.CoverImageUrl = request.CoverImageUrl;
        product.IsPublished = request.IsPublished;
        product.IsFeatured = request.IsFeatured;
        product.CategoryId = request.CategoryId;
        product.BrandId = request.BrandId;
        
        unitOfWork.Products.Update(product);
        await unitOfWork.CompleteAsync(cancellationToken);
        
        return mapper.Map<ProductDto>(product);
    }
}