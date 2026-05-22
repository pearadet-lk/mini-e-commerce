namespace Order.Application.DTOs;

public record OrderItemRequest(int ProductId, int Quantity, decimal Price);
public record CreateOrderRequest(Guid UserId, IReadOnlyList<OrderItemRequest> Items);
public record OrderItemDto(Guid Id, int ProductId, int Quantity, decimal Price);
public record OrderDto(Guid Id, Guid UserId, decimal TotalAmount, string Status, DateTime CreatedAt, IReadOnlyList<OrderItemDto> Items);
