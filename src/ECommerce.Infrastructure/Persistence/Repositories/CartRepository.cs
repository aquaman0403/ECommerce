using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class CartRepository(AppDbContext context) : GenericRepository<Cart>(context), ICartRepository
{
    public async Task<Cart?> GetCartByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(c => c.Items)
            .ThenInclude(ci => ci.Sku)
            .ThenInclude(s => s.Product)
            .Include(c => c.Items)
            .ThenInclude(ci => ci.Sku)
            .ThenInclude(s => s.SkuValues)
            .ThenInclude(sv => sv.AttributeValue)
            .ThenInclude(av => av.Attribute)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }
}