namespace Order.Application.Interfaces;

public interface IInventoryClient
{
    Task<bool> ReserveStockAsync(int productId, int quantity, CancellationToken ct = default);
}
