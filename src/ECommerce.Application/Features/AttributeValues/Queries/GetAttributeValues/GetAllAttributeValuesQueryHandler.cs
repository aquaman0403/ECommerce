using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.AttributeValues.Queries.GetAttributeValues;

public class GetAllAttributeValuesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetAllAttributeValuesQuery, List<AttributeValueDto>>
{
    public async Task<List<AttributeValueDto>> Handle(GetAllAttributeValuesQuery request,
        CancellationToken cancellationToken)
    {
        return await unitOfWork.AttributeValues.GetQueryable()
            .Where(x => x.AttributeId == request.AttributeId)
            .OrderBy(x => x.DisplayOrder)
            .ProjectTo<AttributeValueDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}