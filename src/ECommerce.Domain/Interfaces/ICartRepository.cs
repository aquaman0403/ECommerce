using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface ICartRepository : IGenericRepository<Cart>
{
    Task<Cart?> GetCartByUserIdAsync(Guid userId);
    Task ClearCartAsync(Guid cartId);
    Task RemoveItemsBySkuIdsAsync(Guid cartId, List<Guid> skuIds);
}
