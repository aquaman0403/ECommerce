using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Queries.GetAllReviewsAdmin;

public class GetAllReviewsAdminQuery : IRequest<PagedResult<ReviewDto>>
{
    public int PageNumber { get; set; } = 1;
    public int? PageSize { get; set; } = 10;
    public bool? IsHidden { get; set; }
    public Guid? ProductId { get; set; }
}
