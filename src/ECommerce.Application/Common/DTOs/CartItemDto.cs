namespace ECommerce.Application.Common.DTOs;

public class CartItemDto
{
    public Guid Id { get; set; } // Id của CartItem
    public Guid SkuId { get; set; }
    public string SkuCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImage { get; set; } // Lấy ảnh của Product
    
    // Giá và Số lượng
    public decimal Price { get; set; } // Giá hiện tại (Live Price)
    public decimal? SalePrice { get; set; } // Giá khuyến mãi (nếu có)
    public int Quantity { get; set; }
    
    // Thành tiền (Calculated)
    public decimal SubTotal => (SalePrice ?? Price) * Quantity;
    
    // Thông tin phân loại (Màu, Size...) - dạng chuỗi cho gọn (VD: "Màu: Đỏ, Size: L")
    public string AttributesDescription { get; set; } = string.Empty;
}