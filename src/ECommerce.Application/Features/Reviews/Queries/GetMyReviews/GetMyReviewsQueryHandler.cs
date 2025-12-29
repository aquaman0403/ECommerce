using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Queries.GetMyReviews;

public class GetMyReviewsQueryHandler(IUnitOfWork unitOfWork,ICurrentUserService currentUserService, IMapper mapper)
    : IRequestHandler<GetMyReviewsQuery, List<ReviewDto>>
{
    public async Task<List<ReviewDto>> Handle(GetMyReviewsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        var reviews = await unitOfWork.Reviews.GetByUserIdAsync(userId);
        return mapper.Map<List<ReviewDto>>(reviews);
    }
}
