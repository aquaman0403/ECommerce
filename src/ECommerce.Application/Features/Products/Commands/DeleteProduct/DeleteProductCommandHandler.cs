using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands.DeleteProduct;

public class DeleteProductCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Products.GetByIdAsync(request.Id);
        if (product == null)
            throw new NotFoundException(nameof(Product), request.Id);

        product.IsDeleted = true;
        product.DeletedAt = DateTime.UtcNow;

        foreach (var sku in product.Skus)
        {
            sku.IsDeleted = true;
            sku.DeletedAt = DateTime.Now;
        }
        
        unitOfWork.Products.Update(product);
        await unitOfWork.CompleteAsync(cancellationToken);
    }
}