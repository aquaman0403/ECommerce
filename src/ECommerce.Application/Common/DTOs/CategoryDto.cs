namespace ECommerce.Application.Common.DTOs;

public class CategoryDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
    public List<CategoryDto> SubCategories { get; set; } = [];
}