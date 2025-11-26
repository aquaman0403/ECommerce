using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Brands.Shared;

public class CreateUpdateBrandRequest
{
    [Required(ErrorMessage = "Tên thương hiệu không được để trống")]
    [MaxLength(128)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(512)]
    public string? LogoUrl { get; set; }

    public bool IsPublished { get; set; } = true;
}