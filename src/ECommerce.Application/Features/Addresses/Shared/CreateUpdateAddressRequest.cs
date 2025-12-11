using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Addresses.Shared;

public class CreateUpdateAddressRequest
{
    /// <summary>
    /// Tên gợi nhớ: "Nhà", "Công ty", "Nhà bà ngoại"
    /// </summary>
    [Required(ErrorMessage = "Vui lòng nhập tên địa chỉ")]
    [MaxLength(128)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Tên người nhận hàng
    /// </summary>
    [Required(ErrorMessage = "Vui lòng nhập tên người nhận")]
    [MaxLength(128)]
    public string RecipientName { get; set; } = string.Empty;

    /// <summary>
    /// Số điện thoại người nhận
    /// </summary>
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [MaxLength(32)]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Tên Tỉnh/Thành phố
    /// </summary>
    [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành phố")]
    [MaxLength(128)]
    public string Province { get; set; } = string.Empty;

    /// <summary>
    /// Tên Quận/Huyện (optional - legacy cho GHN)
    /// </summary>
    [MaxLength(128)]
    public string? District { get; set; }

    /// <summary>
    /// Tên Xã/Phường
    /// </summary>
    [Required(ErrorMessage = "Vui lòng chọn xã/phường")]
    [MaxLength(128)]
    public string Ward { get; set; } = string.Empty;

    /// <summary>
    /// Địa chỉ chi tiết (số nhà, đường, ngõ)
    /// </summary>
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ chi tiết")]
    [MaxLength(256)]
    public string AddressLine { get; set; } = string.Empty;

    /// <summary>
    /// Mã bưu chính (optional)
    /// </summary>
    [MaxLength(32)]
    public string? PostalCode { get; set; }

    /// <summary>
    /// Đặt làm địa chỉ mặc định
    /// </summary>
    public bool IsDefault { get; set; }

    // ===== GHN Location IDs =====
    
    /// <summary>
    /// GHN Province ID - lấy từ API /locations/provinces
    /// </summary>
    [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành phố từ danh sách")]
    public int GhnProvinceId { get; set; }

    /// <summary>
    /// GHN District ID - lấy từ API /locations/districts
    /// </summary>
    public int? GhnDistrictId { get; set; }

    /// <summary>
    /// GHN Ward Code - lấy từ API /locations/wards
    /// </summary>
    [Required(ErrorMessage = "Vui lòng chọn xã/phường từ danh sách")]
    public string GhnWardCode { get; set; } = string.Empty;
}
