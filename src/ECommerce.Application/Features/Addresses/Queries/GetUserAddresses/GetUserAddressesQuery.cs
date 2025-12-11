using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Queries.GetUserAddresses;

public class GetUserAddressesQuery : IRequest<List<AddressDto>>
{
}
