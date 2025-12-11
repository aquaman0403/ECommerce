using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Commands.UpdateAddress;

public class UpdateAddressCommandHandler(
    IUnitOfWork unitOfWork, 
    IMapper mapper, 
    ICurrentUserService currentUserService)
    : IRequestHandler<UpdateAddressCommand, AddressDto>
{
    public async Task<AddressDto> Handle(UpdateAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId 
            ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var address = await unitOfWork.Addresses.GetByIntIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Address), request.Id);

        // Chỉ owner mới được sửa
        if (address.UserId != userId)
        {
            throw new UnauthorizedException("Bạn không có quyền sửa địa chỉ này.");
        }

        // Nếu đây là địa chỉ mặc định, clear các địa chỉ mặc định khác
        if (request.IsDefault && !address.IsDefault)
        {
            await unitOfWork.Addresses.ClearDefaultAddressAsync(userId);
        }

        // Map request to entity
        mapper.Map(request, address);

        unitOfWork.Addresses.Update(address);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<AddressDto>(address);
    }
}
