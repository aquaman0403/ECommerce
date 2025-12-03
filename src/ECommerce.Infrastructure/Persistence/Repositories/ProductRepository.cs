using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class ProductRepository(AppDbContext context) : GenericRepository<Product>(context), IProductRepository
{
    public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(Guid categoryId)
    {
        return await _dbSet
            .Where(p => p.CategoryId == categoryId && p.IsPublished)
            .Include(p => p.Skus)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByBrandIdAsync(Guid brandId)
    {
        return await _dbSet
            .Where(p => p.BrandId == brandId && p.IsPublished)
            .Include(p => p.Skus)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetFeaturedProductsAsync(int take)
    {
        return await _dbSet
            .Where(p => p.IsFeatured && p.IsPublished)
            .Include(p => p.Skus)
            .OrderByDescending(p => p.CreatedAt)
            .Take(take)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Product?> GetProductBySlugAsync(string slug)
    {
        return await GetProductDetailQuery().FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished);
    }

    public Task<Product?> GetProductWithDetailsAsync(Guid id)
    {
        return GetProductDetailQuery().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Product>> GetProductsByIdsAsync(IEnumerable<Guid> ids)
    {
        return await _dbSet
            .Where(p => ids.Contains(p.Id))
            .Include(p => p.Skus)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Sku?> GetSkuWithDetailsAsync(Guid skuId)
    {
        return await _context.Set<Sku>()
            .Include(s => s.SkuValues)
            .ThenInclude(sv => sv.AttributeValue)
            .ThenInclude(av => av.Attribute)
            .FirstOrDefaultAsync(s => s.Id == skuId && !s.IsDeleted);
    }

    private IQueryable<Product> GetProductDetailQuery()
    {
        return _dbSet
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Skus)
            .ThenInclude(s => s.SkuValues)
            .ThenInclude(sv => sv.AttributeValue)
            .ThenInclude(av => av.Attribute)
            .AsSplitQuery()
            .AsNoTracking();
    }
}