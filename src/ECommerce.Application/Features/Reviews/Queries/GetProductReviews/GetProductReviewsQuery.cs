using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Queries.GetProductReviews;

public class GetProductReviewsQuery : IRequest<ProductReviewsResponse>
{
    public Guid ProductId { get; set; }
}

public class ProductReviewsResponse
{
    public ProductReviewSummaryDto Summary { get; set; } = new();
    public List<ReviewDto> Reviews { get; set; } = new();
}
