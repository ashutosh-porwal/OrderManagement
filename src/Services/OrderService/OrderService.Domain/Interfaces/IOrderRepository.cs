using OrderService.Domain.Entities;
using Shared.Contracts.Common;

namespace OrderService.Domain.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetWithItemsAsync(Guid orderId, CancellationToken ct = default);
    Task<IEnumerable<Order>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<IEnumerable<Order>> GetAllWithItemsAsync(CancellationToken ct = default);
}
