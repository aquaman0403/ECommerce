using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Addresses.Shared;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Commands.CreateAddress;

public class CreateAddressCommand : CreateUpdateAddressRequest, IRequest<AddressDto>
{
}
