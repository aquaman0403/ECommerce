using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands.UpdateProductSku;

public class UpdateProductSkuCommand : IRequest<SkuDto>
{
    [JsonIgnore] public Guid ProductId { get; set; }
    [JsonIgnore] public Guid SkuId { get; set; }
    [Required] public string SkuCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }
}