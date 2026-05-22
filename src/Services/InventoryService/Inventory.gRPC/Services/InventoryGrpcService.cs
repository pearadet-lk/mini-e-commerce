using Grpc.Core;
using Inventory.gRPC.Data;
using Microsoft.EntityFrameworkCore;
using MiniECommerce.Contracts.Inventory;

namespace Inventory.gRPC.Services;

public class InventoryGrpcService : InventoryService.InventoryServiceBase
{
    private readonly InventoryDbContext _db;

    public InventoryGrpcService(InventoryDbContext db) => _db = db;

    public override async Task<StockResponse> CheckStock(StockRequest request, ServerCallContext context)
    {
        var item = await _db.Items.FindAsync(new object[] { request.ProductId }, context.CancellationToken);
        if (item is null)
            return new StockResponse { Available = false, Quantity = 0 };

        var available = item.Available >= request.Quantity;
        return new StockResponse { Available = available, Quantity = item.Available };
    }

    public override async Task<ReserveStockResponse> ReserveStock(ReserveStockRequest request, ServerCallContext context)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.ProductId == request.ProductId, context.CancellationToken);
        if (item is null)
            return new ReserveStockResponse { Success = false, Message = "Product not found in inventory." };

        if (item.Available < request.Quantity)
            return new ReserveStockResponse { Success = false, Message = "Insufficient stock." };

        item.Reserved += request.Quantity;
        await _db.SaveChangesAsync(context.CancellationToken);

        return new ReserveStockResponse { Success = true, Message = "Stock reserved." };
    }

    public override async Task<ReduceStockResponse> ReduceStock(ReduceStockRequest request, ServerCallContext context)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.ProductId == request.ProductId, context.CancellationToken);
        if (item is null)
            return new ReduceStockResponse { Success = false, Message = "Product not found." };

        if (item.Reserved < request.Quantity && item.Quantity < request.Quantity)
            return new ReduceStockResponse { Success = false, Message = "Cannot reduce stock." };

        item.Reserved = Math.Max(0, item.Reserved - request.Quantity);
        item.Quantity -= request.Quantity;
        await _db.SaveChangesAsync(context.CancellationToken);

        return new ReduceStockResponse { Success = true, Message = "Stock reduced." };
    }
}
