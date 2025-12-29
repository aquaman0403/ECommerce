using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands.ReplyReview;

public class ReplyReviewCommand : IRequest<ReviewDto>
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Nội dung phản hồi không được để trống")]
    [MaxLength(1000)]
    public string Reply { get; set; } = string.Empty;
}
