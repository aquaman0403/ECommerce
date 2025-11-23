namespace ECommerce.Application.Common.DTOs;

public class SkuAttributeDto
{
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? ColorCode { get; set; }
    public int DisplayOrder { get; set; }
}

public class SkuDto
{
    public int Id { get; set; }
    public string SkuCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public List<SkuAttributeDto> Attributes { get; set; } = new();
}

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Summary { get; set; }
    public string? CoverImageUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<SkuDto> Skus { get; set; } = new();
}