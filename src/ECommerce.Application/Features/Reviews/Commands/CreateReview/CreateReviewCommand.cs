using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands.CreateReview;

public class CreateReviewCommand : IRequest<ReviewDto>
{
    [Required(ErrorMessage = "ProductId không được để trống")]
    public Guid ProductId { get; set; }

    [Required(ErrorMessage = "Rating không được để trống")]
    [Range(1, 5, ErrorMessage = "Rating phải từ 1 đến 5")]
    public int Rating { get; set; }

    [MaxLength(256)]
    public string? Title { get; set; }

    [MaxLength(2000)]
    public string? Content { get; set; }

    public List<string>? ImageUrls { get; set; }
}
