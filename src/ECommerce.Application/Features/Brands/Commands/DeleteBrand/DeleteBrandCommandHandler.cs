using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Brands.Commands.DeleteBrand;

public class DeleteBrandCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteBrandCommand>
{
    public async Task Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await unitOfWork.Brands.GetByIdAsync(request.Id);
        if (brand == null)
            throw new NotFoundException(nameof(Brand), request.Id);

        brand.IsDeleted = true;
        brand.DeletedAt = DateTime.UtcNow;
        
        unitOfWork.Brands.Update(brand);
        await unitOfWork.CompleteAsync(cancellationToken);
    }
}