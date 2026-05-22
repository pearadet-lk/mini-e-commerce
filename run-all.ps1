# Starts all Mini E-Commerce services in separate windows (Windows only).
$root = $PSScriptRoot

Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project src/Services/InventoryService/Inventory.gRPC"
Start-Sleep -Seconds 3
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project src/Services/ProductService/Product.API"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project src/Services/UserService/User.API"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project src/Services/OrderService/Order.API"
Start-Sleep -Seconds 2
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project src/ApiGateway/MiniECommerce.ApiGateway"

Write-Host "Services starting. Gateway: http://localhost:5000"
