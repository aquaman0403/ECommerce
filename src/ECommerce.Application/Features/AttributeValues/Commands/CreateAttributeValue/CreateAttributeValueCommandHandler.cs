using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.AttributeValues.Commands.CreateAttributeValue;

public class CreateAttributeValueCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateAttributeValueCommand, AttributeValueDto>
{
    public async Task<AttributeValueDto> Handle(CreateAttributeValueCommand request, CancellationToken cancellationToken)
    {
        var attributeValue = mapper.Map<AttributeValue>(request);

        await unitOfWork.AttributeValues.AddAsync(attributeValue);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<AttributeValueDto>(attributeValue);
    }
}