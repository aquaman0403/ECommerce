namespace ECommerce.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICategoryRepository Categories { get; set; }
    IProductRepository Products { get; set; }
    IBrandRepository Brands { get; set; }
    IAttributeRepository Attributes { get; set; }
    IAttributeValueRepository AttributeValues { get; set; }
    Task<int> CompleteAsync(CancellationToken cancellationToken = default);
}