using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Addresses.Commands.DeleteAddress;

public class DeleteAddressCommandHandler(
    IUnitOfWork unitOfWork, 
    ICurrentUserService currentUserService)
    : IRequestHandler<DeleteAddressCommand, Unit>
{
    public async Task<Unit> Handle(DeleteAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId 
            ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var address = await unitOfWork.Addresses.GetByIntIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Address), request.Id);

        // Chỉ owner mới được xóa
        if (address.UserId != userId)
        {
            throw new UnauthorizedException("Bạn không có quyền xóa địa chỉ này.");
        }

        unitOfWork.Addresses.Delete(address);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Unit.Value;
    }
}
