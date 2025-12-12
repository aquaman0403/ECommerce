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

    public async Task ClearCartAsync(Guid cartId)
    {
        var items = await _context.Set<CartItem>()
            .Where(ci => ci.CartId == cartId)
            .ToListAsync();

        _context.Set<CartItem>().RemoveRange(items);
    }

    public async Task RemoveItemsBySkuIdsAsync(Guid cartId, List<Guid> skuIds)
    {
        var items = await _context.Set<CartItem>()
            .Where(ci => ci.CartId == cartId && skuIds.Contains(ci.SkuId))
            .ToListAsync();
        
        _context.Set<CartItem>().RemoveRange(items);
    }
}