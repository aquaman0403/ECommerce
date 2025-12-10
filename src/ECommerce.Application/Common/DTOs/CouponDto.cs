using ECommerce.Domain.Enums;

namespace ECommerce.Application.Common.DTOs;

public class CouponDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public decimal MinOrderAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public bool IsActive { get; set; }

    // Calculated
    public bool IsExpired => DateTime.UtcNow > EndDate;
    public bool IsUsable => IsActive && !IsExpired && UsedCount < UsageLimit && DateTime.UtcNow >= StartDate;
    public int RemainingUsage => Math.Max(0, UsageLimit - UsedCount);
}