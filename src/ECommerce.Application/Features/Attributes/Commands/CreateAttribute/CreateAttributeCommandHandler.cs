using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Attributes.Commands.CreateAttribute;

public class CreateAttributeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateAttributeCommand, AttributeDto>
{
    public async Task<AttributeDto> Handle(CreateAttributeCommand request, CancellationToken cancellationToken)
    {
        var attribute = mapper.Map<Domain.Entities.Attribute>(request);

        await unitOfWork.Attributes.AddAsync(attribute);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<AttributeDto>(attribute);
    }
}