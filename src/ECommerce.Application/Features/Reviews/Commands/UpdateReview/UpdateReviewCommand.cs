using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands.UpdateReview;

public class UpdateReviewCommand : IRequest<ReviewDto>
{
    public Guid Id { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(256)]
    public string? Title { get; set; }

    [MaxLength(2000)]
    public string? Content { get; set; }

    public List<string>? ImageUrls { get; set; }
}
