namespace ECommerce.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICategoryRepository Categories { get; set; }
    IProductRepository Products { get; set; }
    Task<int> CompleteAsync(CancellationToken cancellationToken = default);
}