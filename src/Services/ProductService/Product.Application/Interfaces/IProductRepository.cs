using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Application.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<ProductEntity>> GetAllAsync(string? search, string? category, CancellationToken ct = default);
    Task<ProductEntity?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductEntity> AddAsync(ProductEntity product, CancellationToken ct = default);
    Task UpdateAsync(ProductEntity product, CancellationToken ct = default);
    Task DeleteAsync(ProductEntity product, CancellationToken ct = default);
}
