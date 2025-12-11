using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Commands.SetDefaultAddress;

public class SetDefaultAddressCommand : IRequest<AddressDto>
{
    public int Id { get; set; }
}
