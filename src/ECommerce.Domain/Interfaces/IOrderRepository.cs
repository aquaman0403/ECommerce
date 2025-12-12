using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Interfaces;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IReadOnlyList<Order>> GetOrdersByUserIdAsync(Guid userId);
    Task<Order?> GetOrderWithDetailsAsync(Guid orderId);
    Task<IReadOnlyList<Order>> GetOrdersByStatusAsync(OrderStatus orderStatus);
    Task<string> GenerateOrderNumberAsync();
}