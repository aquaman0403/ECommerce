using System.ComponentModel.DataAnnotations;
using ECommerce.Domain.Enums;

namespace ECommerce.Application.Features.Payments.Shared;

/// <summary>
/// Request tạo payment URL
/// </summary>
public class CreatePaymentRequest
{
    /// <summary>
    /// ID đơn hàng cần thanh toán
    /// </summary>
    [Required(ErrorMessage = "Vui lòng cung cấp mã đơn hàng")]
    public Guid OrderId { get; set; }

    /// <summary>
    /// Phương thức thanh toán (VnPay, Momo)
    /// </summary>
    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
    public PaymentProvider Provider { get; set; }
}