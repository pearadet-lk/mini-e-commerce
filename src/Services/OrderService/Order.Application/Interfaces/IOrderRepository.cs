using OrderEntity = Order.Domain.Entities.Order;

namespace Order.Application.Interfaces;

public interface IOrderRepository
{
    Task<OrderEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<OrderEntity>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<OrderEntity> AddAsync(OrderEntity order, CancellationToken ct = default);
}
