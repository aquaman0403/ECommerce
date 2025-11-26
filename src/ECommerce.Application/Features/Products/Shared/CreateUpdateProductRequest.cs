using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Products.Shared;

public class CreateUpdateProductRequest
{
    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    [MaxLength(256)]
    public string Name { get; set; } = string.Empty;

    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }
    
    [MaxLength(512)]
    public string? Summary { get; set; }
    
    [MaxLength(512)]
    public string? CoverImageUrl { get; set; }

    public bool IsPublished { get; set; } = false;
    public bool IsFeatured { get; set; } = false;

    [Required]
    public Guid CategoryId { get; set; }
    public Guid? BrandId { get; set; }
}