using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Attributes.Commands.DeleteAttribute;

public class DeleteAttributeCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteAttributeCommand>
{
    public async Task Handle(DeleteAttributeCommand request, CancellationToken cancellationToken)
    {
        var attribute = await unitOfWork.Attributes.GetByIdAsync(request.Id);
        if (attribute == null) throw new NotFoundException(nameof(Domain.Entities.Attribute), request.Id);
        unitOfWork.Attributes.Delete(attribute);
        await unitOfWork.CompleteAsync(cancellationToken);
    }
}