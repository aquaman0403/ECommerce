using ECommerce.Application.Common.DTOs;
using MediatR;
using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Features.Products.Shared;

namespace ECommerce.Application.Features.Products.Commands.CreateProduct;

public class CreateProductSkuRequest
{
    [Required] public string SkuCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }
    
    // Shipping info (gram, cm)
    public int Weight { get; set; } = 200;
    public int? Length { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    
    // Danh sách ID của AttributeValue đã có (Màu Đỏ, Size L...)
    public List<Guid> AttributeValueIds { get; set; } = [];
}

public class CreateProductCommand : CreateUpdateProductRequest, IRequest<ProductDto>
{
    public List<CreateProductSkuRequest> Skus { get; set; } = [];
}