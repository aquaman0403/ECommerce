using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface IWishlistRepository : IGenericRepository<WishlistItem>
{
    Task<IReadOnlyList<WishlistItem>> GetByUserIdAsync(Guid userId);
    Task<WishlistItem?> GetByUserAndProductAsync(Guid userId, Guid productId);
    Task<bool> ExistsAsync(Guid userId, Guid productId);
}