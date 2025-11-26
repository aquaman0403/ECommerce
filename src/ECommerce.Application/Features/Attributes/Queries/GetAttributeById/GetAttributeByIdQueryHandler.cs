using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Attributes.Queries.GetAttributeById;

public class GetAttributeByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetAttributeByIdQuery, AttributeDto>
{
    public async Task<AttributeDto> Handle(GetAttributeByIdQuery request, CancellationToken cancellationToken)
    {
        var attributeDto = await unitOfWork.Attributes.GetQueryable()
            .Where(x => x.Id == request.Id)
            .ProjectTo<AttributeDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);

        return attributeDto ?? throw new NotFoundException(nameof(Domain.Entities.Attribute), request.Id);
    }
}