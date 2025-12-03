using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands.CreateProductSku;

public class CreateProductSkuCommand : IRequest<SkuDto>
{
    [JsonIgnore] public Guid ProductId { get; set; }
    [Required] [MaxLength(128)] public string SkuCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }
    public List<Guid> AttributeValueIds { get; set; } = [];
}