using Grpc.Net.Client;
using MiniECommerce.Contracts.Inventory;
using Microsoft.Extensions.Configuration;
using Order.Application.Interfaces;

namespace Order.Infrastructure.Clients;

public class GrpcInventoryClient : IInventoryClient
{
    private readonly InventoryService.InventoryServiceClient _client;

    public GrpcInventoryClient(IConfiguration config)
    {
        var address = config["InventoryGrpc:Address"] ?? "http://localhost:5004";
        var channel = GrpcChannel.ForAddress(address);
        _client = new InventoryService.InventoryServiceClient(channel);
    }

    public async Task<bool> ReserveStockAsync(int productId, int quantity, CancellationToken ct = default)
    {
        var response = await _client.ReserveStockAsync(
            new ReserveStockRequest { ProductId = productId, Quantity = quantity },
            cancellationToken: ct);

        return response.Success;
    }
}
