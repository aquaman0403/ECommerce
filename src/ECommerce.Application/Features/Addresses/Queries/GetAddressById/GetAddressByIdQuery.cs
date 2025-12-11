using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Queries.GetAddressById;

public class GetAddressByIdQuery : IRequest<AddressDto>
{
    public int Id { get; set; }
}
