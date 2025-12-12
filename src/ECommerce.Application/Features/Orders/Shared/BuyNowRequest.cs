using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Orders.Shared;

public class BuyNowRequest
{
    /// <summary>
    /// SKU ID của sản phẩm muốn mua
    /// </summary>
    [Required(ErrorMessage = "Vui lòng chọn sản phẩm")]
    public Guid SkuId { get; set; }
    
    /// <summary>
    /// Số lượng muốn mua
    /// </summary>
    [Required]
    [Range(1, 100, ErrorMessage = "Số lượng phải từ 1 đến 100")]
    public int Quantity { get; set; } = 1;
    
    /// <summary>
    /// ID địa chỉ giao hàng
    /// </summary>
    [Required(ErrorMessage = "Vui lòng chọn địa chỉ giao hàng")]
    public int AddressId { get; set; }
    
    /// <summary>
    /// Mã giảm giá (optional)
    /// </summary>
    [MaxLength(32)]
    public string? CouponCode { get; set; }
    
    /// <summary>
    /// Ghi chú (optional)
    /// </summary>
    [MaxLength(500)]
    public string? Notes { get; set; }
}
