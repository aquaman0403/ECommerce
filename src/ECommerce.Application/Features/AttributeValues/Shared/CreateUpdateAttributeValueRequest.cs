using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.AttributeValues.Shared;

public class CreateUpdateAttributeValueRequest
{
    // Lưu ý: AttributeId sẽ được lấy từ URL (route) hoặc Command, 
    // không nhất thiết phải có trong body nếu dùng route /api/attributes/{id}/values

    /// <summary>
    /// Giá trị hiển thị (ví dụ: "Đỏ", "Xanh", "XL").
    /// </summary>
    [Required(ErrorMessage = "Giá trị không được để trống")]
    [MaxLength(255)]
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Mã màu Hex (chỉ dùng cho thuộc tính màu sắc, ví dụ: "#FF0000").
    /// </summary>
    [MaxLength(32)]
    public string? ColorCode { get; set; }

    /// <summary>
    /// Thứ tự hiển thị (ví dụ: Size S(1), M(2), L(3)).
    /// </summary>
    public int DisplayOrder { get; set; } = 0;
}