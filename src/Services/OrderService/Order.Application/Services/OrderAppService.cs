using Order.Application.DTOs;
using Order.Application.Interfaces;
using OrderEntity = Order.Domain.Entities.Order;
using OrderItemEntity = Order.Domain.Entities.OrderItem;

namespace Order.Application.Services;

public class OrderAppService
{
    private readonly IOrderRepository _orders;
    private readonly IInventoryClient _inventory;

    public OrderAppService(IOrderRepository orders, IInventoryClient inventory)
    {
        _orders = orders;
        _inventory = inventory;
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        if (request.Items.Count == 0)
            throw new InvalidOperationException("Order must contain at least one item.");

        foreach (var item in request.Items)
        {
            var reserved = await _inventory.ReserveStockAsync(item.ProductId, item.Quantity, ct);
            if (!reserved)
                throw new InvalidOperationException($"Insufficient stock for product {item.ProductId}.");
        }

        var order = new OrderEntity
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Status = "Confirmed",
            CreatedAt = DateTime.UtcNow,
            Items = request.Items.Select(i => new OrderItemEntity
            {
                Id = Guid.NewGuid(),
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };

        order.TotalAmount = order.Items.Sum(i => i.Price * i.Quantity);
        await _orders.AddAsync(order, ct);

        return Map(order);
    }

    public async Task<OrderDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _orders.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("Order not found.");
        return Map(order);
    }

    public async Task<IReadOnlyList<OrderDto>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        var orders = await _orders.GetByUserIdAsync(userId, ct);
        return orders.Select(Map).ToList();
    }

    private static OrderDto Map(OrderEntity o) => new(
        o.Id,
        o.UserId,
        o.TotalAmount,
        o.Status,
        o.CreatedAt,
        o.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.Quantity, i.Price)).ToList());
}
