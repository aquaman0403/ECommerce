using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.AttributeValues.Commands.DeleteAttributeValue;

public class DeleteAttributeValueCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAttributeValueCommand>
{
    public async Task Handle(DeleteAttributeValueCommand request, CancellationToken cancellationToken)
    {
        var value = await unitOfWork.AttributeValues.GetByIdAsync(request.Id);
        if (value == null) throw new NotFoundException(nameof(AttributeValue), request.Id);

        unitOfWork.AttributeValues.Delete(value);
        await unitOfWork.CompleteAsync(cancellationToken);
    }
}