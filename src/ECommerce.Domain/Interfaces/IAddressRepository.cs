using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface IAddressRepository : IGenericRepository<Address>
{
    Task<Address?> GetByIntIdAsync(int id);
    Task<IReadOnlyList<Address>> GetAddressesByUserIdAsync(Guid userId);
    Task<Address?> GetDefaultAddressAsync(Guid userId);
    Task ClearDefaultAddressAsync(Guid userId);
}

