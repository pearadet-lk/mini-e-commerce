namespace Inventory.gRPC.Entities;

public class InventoryItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public int Reserved { get; set; }

    public int Available => Quantity - Reserved;
}
