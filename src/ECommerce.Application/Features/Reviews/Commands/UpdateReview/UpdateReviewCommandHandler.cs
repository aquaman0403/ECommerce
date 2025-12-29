using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands.UpdateReview;

public class UpdateReviewCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IMapper mapper)
    : IRequestHandler<UpdateReviewCommand, ReviewDto>
{
    public async Task<ReviewDto> Handle(UpdateReviewCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var review = await unitOfWork.Reviews.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Review), request.Id);

        if (review.UserId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền sửa đánh giá này.");
        }

        review.Rating = request.Rating;
        review.Title = request.Title;
        review.Content = request.Content;
        review.ImageUrls = request.ImageUrls != null && request.ImageUrls.Count > 0
            ? string.Join("|", request.ImageUrls)
            : null;

        unitOfWork.Reviews.Update(review);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<ReviewDto>(review);
    }
}
