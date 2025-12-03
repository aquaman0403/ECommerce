using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands.UpdateProductSku;

public class UpdateProductSkuCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateProductSkuCommand, SkuDto>
{
    public async Task<SkuDto> Handle(UpdateProductSkuCommand request, CancellationToken cancellationToken)
    {
        var sku = await unitOfWork.Products.GetSkuWithDetailsAsync(request.SkuId);

        if (sku == null)
            throw new NotFoundException(nameof(Sku), request.SkuId);

        if (sku.ProductId != request.ProductId)
            throw new BadRequestException("SKU không thuộc về sản phẩm này.");

        sku.SkuCode = request.SkuCode;
        sku.Price = request.Price;
        sku.SalePrice = request.SalePrice;
        sku.Quantity = request.Quantity;
        sku.ImageUrl = request.ImageUrl;

        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<SkuDto>(sku);
    }
}