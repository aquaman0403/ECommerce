using MediatR;

namespace ECommerce.Application.Features.Attributes.Commands.DeleteAttribute;

public class DeleteAttributeCommand : IRequest
{
    public Guid Id { get; set; }
}