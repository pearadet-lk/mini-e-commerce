namespace Product.Application.DTOs;

public record ProductDto(int Id, string Name, decimal Price, int Stock, string Category, DateTime CreatedAt);
public record CreateProductRequest(string Name, decimal Price, int Stock, string Category);
public record UpdateProductRequest(string Name, decimal Price, int Stock, string Category);
public record UpdateStockRequest(int Stock);
