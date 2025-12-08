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
}