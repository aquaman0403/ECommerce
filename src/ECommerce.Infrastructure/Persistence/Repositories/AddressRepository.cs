using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class AddressRepository(AppDbContext context) 
    : GenericRepository<Address>(context), IAddressRepository
{
    public async Task<Address?> GetByIntIdAsync(int id)
    {
        return await _context.Addresses.FindAsync(id);
    }

    public async Task<IReadOnlyList<Address>> GetAddressesByUserIdAsync(Guid userId)
    {
        return await _context.Addresses
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Address?> GetDefaultAddressAsync(Guid userId)
    {
        return await _context.Addresses
            .FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault);
    }

    public async Task ClearDefaultAddressAsync(Guid userId)
    {
        var addresses = await _context.Addresses
            .Where(a => a.UserId == userId && a.IsDefault)
            .ToListAsync();
        
        foreach (var address in addresses)
        {
            address.IsDefault = false;
        }
    }
}

