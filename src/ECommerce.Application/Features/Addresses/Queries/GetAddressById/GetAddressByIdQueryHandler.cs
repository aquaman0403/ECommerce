using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Queries.GetAddressById;

public class GetAddressByIdQueryHandler(
    IUnitOfWork unitOfWork, 
    IMapper mapper,
    ICurrentUserService currentUserService)
    : IRequestHandler<GetAddressByIdQuery, AddressDto>
{
    public async Task<AddressDto> Handle(GetAddressByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId 
            ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var address = await unitOfWork.Addresses.GetByIntIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Address), request.Id);

        // Chỉ owner mới được xem
        if (address.UserId != userId)
        {
            throw new UnauthorizedException("Bạn không có quyền xem địa chỉ này.");
        }

        return mapper.Map<AddressDto>(address);
    }
}
