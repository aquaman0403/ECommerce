using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Queries.GetProductReviews;

public class GetProductReviewsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetProductReviewsQuery, ProductReviewsResponse>
{
    public async Task<ProductReviewsResponse> Handle(GetProductReviewsQuery request, CancellationToken cancellationToken)
    {
        var reviews = await unitOfWork.Reviews.GetByProductIdAsync(request.ProductId);
        var reviewDtos = mapper.Map<List<ReviewDto>>(reviews);

        var summary = new ProductReviewSummaryDto
        {
            AverageRating = reviews.Count > 0 ? Math.Round(reviews.Average(r => r.Rating), 1) : 0,
            TotalReviews = reviews.Count,
            RatingBreakdown = Enumerable.Range(1, 5)
                .ToDictionary(rating => rating, rating => reviews.Count(r => r.Rating == rating))
        };

        return new ProductReviewsResponse
        {
            Summary = summary,
            Reviews = reviewDtos
        };
    }
}
