using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Addresses.Shared;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Commands.UpdateAddress;

public class UpdateAddressCommand : CreateUpdateAddressRequest, IRequest<AddressDto>
{
    public int Id { get; set; }
}
