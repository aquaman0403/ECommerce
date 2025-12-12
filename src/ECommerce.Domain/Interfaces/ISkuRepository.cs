using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface ISkuRepository : IGenericRepository<Sku>
{
    Task<Sku?> GetBySkuCodeAsync(string skuCode);
    Task<Sku?> GetSkuWithProductAsync(Guid skuId);
}
