using System.ComponentModel.DataAnnotations;
using ECommerce.Domain.Enums;

namespace ECommerce.Application.Features.Coupons.Shared;

public class CreateUpdateCouponRequest
{
    [Required(ErrorMessage = "Mã giảm giá không được để trống")]
    [MaxLength(32)]
    public string Code { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? Description { get; set; }
    public DiscountType DiscountType { get; set; }
    [Range(0.01, double.MaxValue, ErrorMessage = "Giá trị giảm phải lớn hơn 0")]
    public decimal DiscountValue { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    [Range(0, double.MaxValue)]
    public decimal MinOrderAmount { get; set; } = 0;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Số lần sử dụng tối thiểu là 1")]
    public int UsageLimit { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}