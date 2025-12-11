using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Queries.GetUserAddresses;

public class GetUserAddressesQueryHandler(
    IUnitOfWork unitOfWork, 
    IMapper mapper,
    ICurrentUserService currentUserService)
    : IRequestHandler<GetUserAddressesQuery, List<AddressDto>>
{
    public async Task<List<AddressDto>> Handle(GetUserAddressesQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId 
            ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var addresses = await unitOfWork.Addresses.GetAddressesByUserIdAsync(userId);
        
        return mapper.Map<List<AddressDto>>(addresses);
    }
}
