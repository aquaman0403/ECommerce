using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Attributes.Queries.GetAttributeById;

public class GetAttributeByIdQuery : IRequest<AttributeDto>
{
    public Guid Id { get; set; }
}