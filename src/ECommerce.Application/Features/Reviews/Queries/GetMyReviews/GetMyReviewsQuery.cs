using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Queries.GetMyReviews;

public class GetMyReviewsQuery : IRequest<List<ReviewDto>> { }
