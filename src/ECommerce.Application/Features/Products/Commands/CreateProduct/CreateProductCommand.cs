using ECommerce.Application.Common.DTOs;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Products.Commands.CreateProduct;

public class CreateProductSkuRequest
{
    [Required] public string SkuCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }
    
    // Danh sách ID của AttributeValue đã có (Màu Đỏ, Size L...)
    public List<Guid> AttributeValueIds { get; set; } = [];
}

public class CreateProductCommand : IRequest<ProductDto>
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }
    public string? Summary { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsPublished { get; set; } = true;
    public bool IsFeatured { get; set; } = false;
    
    [Required] public Guid CategoryId { get; set; }
    public Guid? BrandId { get; set; }

    public List<CreateProductSkuRequest> Skus { get; set; } = [];
}