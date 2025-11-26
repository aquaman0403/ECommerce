using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Attributes.Commands.UpdateAttribute;

public class UpdateAttributeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateAttributeCommand, AttributeDto>
{
    public async Task<AttributeDto> Handle(UpdateAttributeCommand request, CancellationToken cancellationToken)
    {
        var attribute = await unitOfWork.Attributes.GetByIdAsync(request.Id);
        if (attribute == null) throw new NotFoundException(nameof(Domain.Entities.Attribute), request.Id);

        attribute.Code = request.Code;
        attribute.Label = request.Label;
        attribute.DisplayOrder = request.DisplayOrder;

        unitOfWork.Attributes.Update(attribute);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<AttributeDto>(attribute);
    }
}