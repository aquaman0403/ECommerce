using System.Text.Json.Serialization;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Products.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommand : CreateUpdateProductRequest, IRequest<ProductDto>
{
    [JsonIgnore] public Guid Id { get; set; }
}