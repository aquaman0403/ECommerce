using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Categories.Shared;

public class CreateUpdateCategoryRequest
{
    [Required(ErrorMessage = "Tên danh mục không được để trống")]
    [MaxLength(128)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(512)]
    public string? ImageUrl { get; set; }

    public bool IsPublished { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;
    public Guid? ParentId { get; set; }
}