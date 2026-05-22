using Inventory.gRPC.Data;
using Inventory.gRPC.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("InventoryDb")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    db.Database.EnsureCreated();

    if (!db.Items.Any())
    {
        db.Items.AddRange(
            new Inventory.gRPC.Entities.InventoryItem { ProductId = 1, Quantity = 100 },
            new Inventory.gRPC.Entities.InventoryItem { ProductId = 2, Quantity = 50 },
            new Inventory.gRPC.Entities.InventoryItem { ProductId = 3, Quantity = 75 });
        db.SaveChanges();
    }
}

app.MapGrpcService<InventoryGrpcService>();
app.MapGet("/", () => "Inventory gRPC service is running.");
app.Run();
