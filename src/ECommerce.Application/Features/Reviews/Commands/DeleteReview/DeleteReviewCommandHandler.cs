using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands.DeleteReview;

public class DeleteReviewCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<DeleteReviewCommand>
{
    public async Task Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var review = await unitOfWork.Reviews.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Review), request.Id);

        if (review.UserId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền xóa đánh giá này.");
        }

        // Hard delete
        unitOfWork.Reviews.Delete(review);
        await unitOfWork.CompleteAsync(cancellationToken);
    }
}
