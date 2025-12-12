using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Orders.Shared;

public class CreateOrderRequest
{
    /// <summary>
    /// ID địa chỉ giao hàng (đã lưu trước đó)
    /// </summary>
    [Required(ErrorMessage = "Vui lòng chọn địa chỉ giao hàng")]
    public int AddressId { get; set; }
    
    /// <summary>
    /// Danh sách SKU ID muốn mua từ giỏ hàng.
    /// Nếu null hoặc rỗng = mua toàn bộ giỏ hàng.
    /// </summary>
    public List<Guid>? SkuIds { get; set; }
    
    /// <summary>
    /// Mã giảm giá (optional)
    /// </summary>
    [MaxLength(32)]
    public string? CouponCode { get; set; }
    
    /// <summary>
    /// Ghi chú đơn hàng (optional)
    /// </summary>
    [MaxLength(500)]
    public string? Notes { get; set; }
}
