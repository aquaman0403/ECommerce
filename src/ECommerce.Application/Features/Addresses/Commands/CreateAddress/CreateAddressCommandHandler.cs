using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Commands.CreateAddress;

public class CreateAddressCommandHandler(
    IUnitOfWork unitOfWork, 
    IMapper mapper, 
    ICurrentUserService currentUserService)
    : IRequestHandler<CreateAddressCommand, AddressDto>
{
    public async Task<AddressDto> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId 
            ?? throw new UnauthorizedException("Vui lòng đăng nhập để thêm địa chỉ.");

        // Nếu đây là địa chỉ mặc định, clear các địa chỉ mặc định khác
        if (request.IsDefault)
        {
            await unitOfWork.Addresses.ClearDefaultAddressAsync(userId);
        }

        var address = mapper.Map<Address>(request);
        address.UserId = userId;

        await unitOfWork.Addresses.AddAsync(address);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<AddressDto>(address);
    }
}
