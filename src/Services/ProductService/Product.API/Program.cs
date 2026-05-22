using Microsoft.EntityFrameworkCore;
using Product.Infrastructure;
using Product.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProductInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
    db.Database.EnsureCreated();

    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product.Domain.Entities.Product { Name = "Wireless Mouse", Price = 29.99m, Stock = 100, Category = "Electronics" },
            new Product.Domain.Entities.Product { Name = "Mechanical Keyboard", Price = 89.99m, Stock = 50, Category = "Electronics" },
            new Product.Domain.Entities.Product { Name = "USB-C Hub", Price = 45.00m, Stock = 75, Category = "Accessories" });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
