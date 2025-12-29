using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class ReviewRepository(AppDbContext context) : GenericRepository<Review>(context), IReviewRepository
{
    public async Task<IReadOnlyList<Review>> GetByProductIdAsync(Guid productId)
    {
        return await _dbSet
            .Include(r => r.User)
            .Where(r => r.ProductId == productId && !r.IsHidden)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Review>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(r => r.Product)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> HasUserReviewedAsync(Guid userId, Guid productId)
    {
        return await _dbSet.AnyAsync(r => r.UserId == userId && r.ProductId == productId);
    }

    public async Task<Review?> GetByUserAndProductAsync(Guid userId, Guid productId)
    {
        return await _dbSet.FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId);
    }

    public async Task<double> GetAverageRatingAsync(Guid productId)
    {
        var ratings = await _dbSet
            .Where(r => r.ProductId == productId && !r.IsHidden)
            .Select(r => r.Rating)
            .ToListAsync();

        return ratings.Count > 0 ? ratings.Average() : 0;
    }

    public async Task<int> GetReviewCountAsync(Guid productId)
    {
        return await _dbSet.CountAsync(r => r.ProductId == productId && !r.IsHidden);
    }
}