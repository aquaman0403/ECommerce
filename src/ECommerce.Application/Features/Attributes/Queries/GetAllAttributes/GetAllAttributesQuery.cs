using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Attributes.Queries.GetAllAttributes;

public class GetAllAttributesQuery : IRequest<List<AttributeDto>>
{
    
}