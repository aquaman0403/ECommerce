using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.Utils;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper
) : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Tạo Slug
        var baseSlug = UrlSlugger.GenerateSlug(request.Name);
        var finalSlug = baseSlug;
        var cnt = 1;

        while (await unitOfWork.Products.GetQueryable().AnyAsync(p => p.Slug == finalSlug, cancellationToken: cancellationToken))
        {
            finalSlug = $"{baseSlug}-{cnt}";
            cnt++;
        }

        // Map Product
        var product = mapper.Map<Product>(request);
        product.Slug = finalSlug;

        // Xử lý SKUs
        if (request.Skus.Count != 0)
        {
            foreach (var skuReq in request.Skus)
            {
                var sku = new Sku
                {
                    SkuCode = skuReq.SkuCode,
                    Price = skuReq.Price,
                    SalePrice = skuReq.SalePrice,
                    Quantity = skuReq.Quantity,
                    ImageUrl = skuReq.ImageUrl,
                    Weight = skuReq.Weight,
                    Height = skuReq.Height,
                    Width = skuReq.Width,
                    Length = skuReq.Length
                };

                // Tạo liên kết SkuValue từ AttributeValueIds
                foreach (var attrValId in skuReq.AttributeValueIds)
                {
                    // Kiểm tra AttributeValue có tồn tại không (tùy chọn, nhưng nên làm để tránh lỗi FK)
                    // var attrVal = await unitOfWork.AttributeValues.GetByIdAsync(attrValId);
                    // if (attrVal == null) throw new NotFoundException("AttributeValue", attrValId);
                    sku.SkuValues.Add(new SkuValue
                    {
                        AttributeValueId = attrValId
                    });
                }

                product.Skus.Add(sku);
            }
        }

        await unitOfWork.Products.AddAsync(product);
        await unitOfWork.CompleteAsync(cancellationToken);
        
        var createdProduct = await unitOfWork.Products.GetProductWithDetailsAsync(product.Id);
        return mapper.Map<ProductDto>(createdProduct);
    }
}