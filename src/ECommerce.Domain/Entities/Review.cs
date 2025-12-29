using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ECommerce.Domain.Entities;

public class Review : AuditableEntity<Guid>
{
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }

    /// <summary>
    /// OrderId để verify user đã mua sản phẩm
    /// </summary>
    public Guid OrderId { get; set; }

    /// <summary>
    /// Rating từ 1-5 sao
    /// </summary>
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(256)]
    public string? Title { get; set; }
    [MaxLength(2000)]
    public string? Content { get; set; }

    /// <summary>
    /// Phản hồi từ Admin/Shop
    /// </summary>
    [MaxLength(1000)]
    public string? AdminReply { get; set; }

    public DateTime? AdminReplyAt { get; set; }

    /// <summary>
    /// Danh sách URL ảnh (pipe-separated)
    /// </summary>
    [MaxLength(2000)]
    public string? ImageUrls { get; set; }

    /// <summary>
    /// Số lượt report (cho tính năng report sau này)
    /// </summary>
    public int ReportCount { get; set; } = 0;

    /// <summary>
    /// Admin đã ẩn review này (do vi phạm)
    /// </summary>
    public bool IsHidden { get; set; } = false;

    // Navigation Properties
    public virtual AppUser User { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
    public virtual Order Order { get; set; } = null!;
}