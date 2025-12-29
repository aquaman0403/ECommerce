using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands.HideReview;

public class HideReviewCommand : IRequest<ReviewDto>
{
    public Guid Id { get; set; }
    public bool IsHidden { get; set; } = true;
}
