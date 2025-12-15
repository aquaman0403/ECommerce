namespace ECommerce.Application.Common.DTOs;

public class WishlistItemDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? CoverImageUrl { get; set; }
    public decimal MinPrice { get; set; }
    public decimal? MinSalePrice { get; set; }
    public bool InStock { get; set; }
    public DateTime AddedAt { get; set; }
}