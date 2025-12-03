using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands.DeleteProductSku;

public class DeleteProductSkuCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteProductSkuCommand>
{
    public async Task Handle(DeleteProductSkuCommand request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Products.GetProductWithDetailsAsync(request.ProductId);
        if (product == null)
            throw new NotFoundException(nameof(Product), request.ProductId);
        
        var sku = product.Skus.FirstOrDefault(s => s.Id == request.SkuId);
        if (sku == null)
            throw new NotFoundException(nameof(Sku), request.SkuId);
        
        sku.IsDeleted = true;
        sku.DeletedAt = DateTime.UtcNow;
        
        unitOfWork.Products.Update(product);
        await unitOfWork.CompleteAsync(cancellationToken);
    }
}