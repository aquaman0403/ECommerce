using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Commands.SetDefaultAddress;

public class SetDefaultAddressCommandHandler(
    IUnitOfWork unitOfWork, 
    IMapper mapper,
    ICurrentUserService currentUserService)
    : IRequestHandler<SetDefaultAddressCommand, AddressDto>
{
    public async Task<AddressDto> Handle(SetDefaultAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId 
            ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var address = await unitOfWork.Addresses.GetByIntIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Address), request.Id);

        // Chỉ owner mới được thay đổi
        if (address.UserId != userId)
        {
            throw new UnauthorizedException("Bạn không có quyền thay đổi địa chỉ này.");
        }

        // Clear tất cả địa chỉ mặc định khác
        await unitOfWork.Addresses.ClearDefaultAddressAsync(userId);

        // Set địa chỉ này làm mặc định
        address.IsDefault = true;
        unitOfWork.Addresses.Update(address);
        
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<AddressDto>(address);
    }
}
