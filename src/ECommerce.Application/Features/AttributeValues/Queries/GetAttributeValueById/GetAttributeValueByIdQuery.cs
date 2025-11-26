using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.AttributeValues.Queries.GetAttributeValueById;

public class GetAttributeValueByIdQuery : IRequest<AttributeValueDto>
{
    public Guid Id { get; set; }
}