using MediatR;

namespace ECommerce.Application.Features.Addresses.Commands.DeleteAddress;

public class DeleteAddressCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
