using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Commands.CreateProductSku;

public class CreateProductSkuCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateProductSkuCommand, SkuDto>
{
    public async Task<SkuDto> Handle(CreateProductSkuCommand request, CancellationToken cancellationToken)
    {
        var productExists = await unitOfWork.Products.GetQueryable()
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);
        if (!productExists) throw new NotFoundException(nameof(Product), request.ProductId);

        var attributeValues = await unitOfWork.AttributeValues.GetQueryable()
            .Include(av => av.Attribute)
            .Where(av => request.AttributeValueIds.Contains(av.Id))
            .ToListAsync(cancellationToken);

        if (attributeValues.Count != request.AttributeValueIds.Count)
        {
            throw new BadRequestException("Một số giá trị thuộc tính không tồn tại.", "INVALID_ATTRIBUTES");
        }

        var sku = new Sku
        {
            ProductId = request.ProductId,
            SkuCode = request.SkuCode,
            Price = request.Price,
            SalePrice = request.SalePrice,
            Quantity = request.Quantity,
            ImageUrl = request.ImageUrl
        };

        foreach (var av in attributeValues)
        {
            sku.SkuValues.Add(new SkuValue
            {
                AttributeValueId = av.Id,
                AttributeValue = av
            });
        }

        var product = await unitOfWork.Products.GetByIdAsync(request.ProductId);

        if (product == null)
            throw new NotFoundException(nameof(Product), request.ProductId);

        product.Skus.Add(sku);
        unitOfWork.Products.Update(product);

        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<SkuDto>(sku);
    }
}