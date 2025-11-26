using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.AttributeValues.Queries.GetAttributeValueById;

public class GetAttributeValueByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetAttributeValueByIdQuery, AttributeValueDto>
{
    public async Task<AttributeValueDto> Handle(GetAttributeValueByIdQuery request, CancellationToken cancellationToken)
    {
        var attributeValue = await unitOfWork.AttributeValues.GetByIdAsync(request.Id);

        return attributeValue == null
            ? throw new NotFoundException(nameof(AttributeValue), request.Id)
            : mapper.Map<AttributeValueDto>(attributeValue);
    }
}