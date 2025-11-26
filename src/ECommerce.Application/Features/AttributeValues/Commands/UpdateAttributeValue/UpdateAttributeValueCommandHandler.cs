using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.AttributeValues.Commands.UpdateAttributeValue;

public class UpdateAttributeValueCommandHandler(IUnitOfWork unitOfWork, IMapper mapper) 
    : IRequestHandler<UpdateAttributeValueCommand, AttributeValueDto>
{
    public async Task<AttributeValueDto> Handle(UpdateAttributeValueCommand request, CancellationToken cancellationToken)
    {
        var value = await unitOfWork.AttributeValues.GetByIdAsync(request.Id);
        if (value == null) throw new NotFoundException(nameof(AttributeValue), request.Id);

        value.Value = request.Value;
        value.ColorCode = request.ColorCode;
        value.DisplayOrder = request.DisplayOrder;

        unitOfWork.AttributeValues.Update(value);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<AttributeValueDto>(value);
    }
}