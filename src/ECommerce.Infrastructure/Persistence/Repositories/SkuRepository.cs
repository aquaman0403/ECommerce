using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class SkuRepository(AppDbContext context) : GenericRepository<Sku>(context), ISkuRepository
{
    public async Task<Sku?> GetBySkuCodeAsync(string skuCode)
    {
        return await _dbSet.AsNoTracking().FirstOrDefaultAsync(s => s.SkuCode == skuCode && !s.IsDeleted);
    }

    public async Task<Sku?> GetSkuWithProductAsync(Guid skuId)
    {
        return await _dbSet
            .Include(s => s.Product)
            .FirstOrDefaultAsync(s => s.Id == skuId && !s.IsDeleted);
    }

    public async Task<IReadOnlyList<Sku>> GetSkusWithProductByIdsAsync(IEnumerable<Guid> skuIds)
    {
        var idList = skuIds.ToList();
        return await _dbSet
            .Include(s => s.Product)
            .Where(s => idList.Contains(s.Id) && !s.IsDeleted)
            .ToListAsync();
    }
}

