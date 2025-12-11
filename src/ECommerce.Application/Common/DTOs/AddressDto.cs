namespace ECommerce.Application.Common.DTOs;

public class AddressDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string RecipientName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    
    // Địa giới hành chính mới (từ 1/7/2025)
    public string Province { get; set; } = string.Empty;
    public string? District { get; set; }  // Optional - legacy
    public string Ward { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;
    
    public string Country { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public bool IsDefault { get; set; }
    
    // GHN IDs for shipping calculation
    public int? GhnProvinceId { get; set; }
    public int? GhnDistrictId { get; set; }
    public string? GhnWardCode { get; set; }
    
    // Computed property
    public string FullAddress => string.IsNullOrEmpty(District)
        ? $"{AddressLine}, {Ward}, {Province}"
        : $"{AddressLine}, {Ward}, {District}, {Province}";
}
