using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands.HideReview;

public class HideReviewCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<HideReviewCommand, ReviewDto>
{
    public async Task<ReviewDto> Handle(HideReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await unitOfWork.Reviews.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Review), request.Id);

        review.IsHidden = request.IsHidden;

        unitOfWork.Reviews.Update(review);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<ReviewDto>(review);
    }
}
