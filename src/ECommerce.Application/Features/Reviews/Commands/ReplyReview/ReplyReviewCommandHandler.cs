using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands.ReplyReview;

public class ReplyReviewCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ReplyReviewCommand, ReviewDto>
{
    public async Task<ReviewDto> Handle(ReplyReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await unitOfWork.Reviews.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Review), request.Id);

        review.AdminReply = request.Reply;
        review.AdminReplyAt = DateTime.UtcNow;

        unitOfWork.Reviews.Update(review);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<ReviewDto>(review);
    }
}
