using Product.Application.DTOs;
using Product.Application.Interfaces;
using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Application.Services;

public class ProductAppService
{
    private readonly IProductRepository _products;

    public ProductAppService(IProductRepository products) => _products = products;

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(string? search, string? category, CancellationToken ct = default)
    {
        var items = await _products.GetAllAsync(search, category, ct);
        return items.Select(Map).ToList();
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var product = await _products.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("Product not found.");
        return Map(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var product = new ProductEntity
        {
            Name = request.Name,
            Price = request.Price,
            Stock = request.Stock,
            Category = request.Category,
            CreatedAt = DateTime.UtcNow
        };

        await _products.AddAsync(product, ct);
        return Map(product);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var product = await _products.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("Product not found.");

        product.Name = request.Name;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.Category = request.Category;

        await _products.UpdateAsync(product, ct);
        return Map(product);
    }

    public async Task<ProductDto> UpdateStockAsync(int id, UpdateStockRequest request, CancellationToken ct = default)
    {
        var product = await _products.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("Product not found.");

        product.Stock = request.Stock;
        await _products.UpdateAsync(product, ct);
        return Map(product);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await _products.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("Product not found.");
        await _products.DeleteAsync(product, ct);
    }

    private static ProductDto Map(ProductEntity p) =>
        new(p.Id, p.Name, p.Price, p.Stock, p.Category, p.CreatedAt);
}
