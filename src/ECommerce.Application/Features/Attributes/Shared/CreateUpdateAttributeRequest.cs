using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Attributes.Shared;

public class CreateUpdateAttributeRequest
{
    /// <summary>
    /// Mã định danh thuộc tính (ví dụ: "color", "size").
    /// Nên viết thường, không dấu, không khoảng trắng.
    /// </summary>
    [Required(ErrorMessage = "Mã thuộc tính không được để trống")]
    [MaxLength(128)]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Mã chỉ được chứa chữ cái, số và dấu gạch dưới.")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Tên hiển thị của thuộc tính (ví dụ: "Màu sắc", "Kích cỡ").
    /// </summary>
    [Required(ErrorMessage = "Tên hiển thị không được để trống")]
    [MaxLength(128)]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// Thứ tự hiển thị (ví dụ: Màu sắc (1) hiển thị trước Kích cỡ (2)).
    /// </summary>
    public int DisplayOrder { get; set; } = 0;
}