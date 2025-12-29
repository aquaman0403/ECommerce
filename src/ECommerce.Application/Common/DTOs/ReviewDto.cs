namespace ECommerce.Application.Common.DTOs;

public class ReviewDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? ProductSlug { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? UserAvatar { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string? Content { get; set; }
    public List<string> ImageUrls { get; set; } = new();
    public string? AdminReply { get; set; }
    public DateTime? AdminReplyAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsHidden { get; set; }
}

public class ProductReviewSummaryDto
{
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public Dictionary<int, int> RatingBreakdown { get; set; } = new();
}
