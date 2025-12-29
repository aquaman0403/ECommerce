using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class WishlistRepository(AppDbContext context) : GenericRepository<WishlistItem>(context), IWishlistRepository
{
    public async Task<IReadOnlyList<WishlistItem>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(w => w.Product)
                .ThenInclude(p => p.Skus)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }


    public async Task<WishlistItem?> GetByUserAndProductAsync(Guid userId, Guid productId)
    {
        return await _dbSet.FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid productId)
    {
        return await _dbSet.AnyAsync(w => w.UserId == userId && w.ProductId == productId);
    }
}