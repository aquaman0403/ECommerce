using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Attributes.Queries.GetAllAttributes;

public class GetAllAttributesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetAllAttributesQuery, List<AttributeDto>>
{
    public async Task<List<AttributeDto>> Handle(GetAllAttributesQuery request, CancellationToken cancellationToken)
    {
        return await unitOfWork.Attributes.GetQueryable()
            .OrderBy(x => x.DisplayOrder)
            .ProjectTo<AttributeDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}