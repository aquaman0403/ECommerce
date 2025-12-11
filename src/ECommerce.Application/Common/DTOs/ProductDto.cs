namespace ECommerce.Application.Common.DTOs;

public class SkuAttributeDto
{
    public Guid AttributeId { get; set; }
    public string AttributeName { get; set; } = string.Empty;
    public string AttributeCode { get; set; } = string.Empty;
    
    public Guid ValueId { get; set; }
    public string Value { get; set; } = string.Empty;
    public string? ColorCode { get; set; }
}

public class SkuDto
{
    public Guid Id { get; set; }
    public string SkuCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }
    
    // Shipping info
    public int Weight { get; set; }      // gram
    public int? Length { get; set; }     // cm
    public int? Width { get; set; }      // cm
    public int? Height { get; set; }     // cm
    
    public List<SkuAttributeDto> Attributes { get; set; } = [];
}

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Summary { get; set; }
    public string? CoverImageUrl { get; set; }
    
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Guid? BrandId { get; set; }
    public string? BrandName { get; set; }
    
    public List<SkuDto> Skus { get; set; } = [];
}