using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(Guid categoryId);
    Task<IEnumerable<Product>> GetProductsByBrandIdAsync(Guid brandId);
    Task<IEnumerable<Product>> GetFeaturedProductsAsync(int take);
    Task<Product?> GetProductBySlugAsync(string slug);
    Task<Product?> GetProductWithDetailsAsync(Guid id);
    Task<IEnumerable<Product>> GetProductsByIdsAsync(IEnumerable<Guid> ids);
    Task<Sku?> GetSkuWithDetailsAsync(Guid skuId);
}