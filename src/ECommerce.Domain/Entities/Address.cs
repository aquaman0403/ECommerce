using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class Address : AuditableEntity<int>
{
    public Guid UserId { get; set; }

    /// <summary>
    /// Tên gợi nhớ: "Nhà", "Công ty", "Nhà bà ngoại"
    /// </summary>
    [Required]
    [MaxLength(128)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Tên người nhận hàng
    /// </summary>
    [Required]
    [MaxLength(128)]
    public string RecipientName { get; set; } = string.Empty;

    /// <summary>
    /// Số điện thoại người nhận
    /// </summary>
    [Required]
    [MaxLength(32)]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Tỉnh/Thành phố (cấp 1 - hành chính mới từ 1/7/2025)
    /// </summary>
    [Required]
    [MaxLength(128)]
    public string Province { get; set; } = string.Empty;

    /// <summary>
    /// Quận/Huyện (optional - legacy, dùng cho tương thích với GHN)
    /// </summary>
    [MaxLength(128)]
    public string? District { get; set; }

    /// <summary>
    /// Xã/Phường (cấp 2 - hành chính mới từ 1/7/2025, trực thuộc tỉnh)
    /// </summary>
    [Required]
    [MaxLength(128)]
    public string Ward { get; set; } = string.Empty;

    /// <summary>
    /// Địa chỉ chi tiết (số nhà, đường, ngõ - nhập tay)
    /// </summary>
    [Required]
    [MaxLength(256)]
    public string AddressLine { get; set; } = string.Empty;

    /// <summary>
    /// Địa chỉ mặc định của user
    /// </summary>
    public bool IsDefault { get; set; }

    // ===== GHN Location IDs for shipping calculation =====
    
    /// <summary>
    /// GHN Province ID
    /// </summary>
    public int? GhnProvinceId { get; set; }

    /// <summary>
    /// GHN District ID (legacy - vẫn cần cho GHN API)
    /// </summary>
    public int? GhnDistrictId { get; set; }

    /// <summary>
    /// GHN Ward Code
    /// </summary>
    [MaxLength(16)]
    public string? GhnWardCode { get; set; }

    // ===== Navigation Properties =====
    public virtual AppUser User { get; set; } = null!;
}
