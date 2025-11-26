using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.AttributeValues.Queries.GetAttributeValues;

public class GetAllAttributeValuesQuery : IRequest<List<AttributeValueDto>>
{
    public Guid AttributeId { get; set; }
}