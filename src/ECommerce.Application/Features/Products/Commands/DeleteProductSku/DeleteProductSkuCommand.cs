using MediatR;

namespace ECommerce.Application.Features.Products.Commands.DeleteProductSku;

public class DeleteProductSkuCommand : IRequest
{
    public Guid ProductId { get; set; }
    public Guid SkuId { get; set; }
}