using MediatR;

namespace ECommerce.Application.Features.AttributeValues.Commands.DeleteAttributeValue;

public class DeleteAttributeValueCommand : IRequest
{
    public Guid Id { get; set; }
}