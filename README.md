# Mini E-Commerce System

A learning-oriented microservices e-commerce backend based on ASP.NET Core 10, PostgreSQL, REST, gRPC, and a YARP API Gateway.

## Architecture

```
[ Client / Postman ]
        |
   API Gateway — **YARP** :5000
   -------------------------
   |          |          |
   v          v          v
User API   Product API  Order API
:5001      :5002        :5003
REST       REST         REST
                              |
                         gRPC call
                              v
                    Inventory gRPC :5004
                              |
                    PostgreSQL (4 databases)
```

## Services

| Service | Port | Protocol | Database |
|---------|------|----------|----------|
| API Gateway | 5000 | **YARP** reverse proxy | — |
| User API | 5001 | REST + JWT | `userdb` (5432) |
| Product API | 5002 | REST | `productdb` (5433) |
| Order API | 5003 | REST | `orderdb` (5434) |
| Inventory | 5004 | gRPC | `inventorydb` (5435) |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (for PostgreSQL)

## Quick Start

### 1. Start databases

```bash
docker compose up -d
```

### 2. Run services (separate terminals)

```bash
dotnet run --project src/Services/InventoryService/Inventory.gRPC
dotnet run --project src/Services/ProductService/Product.API
dotnet run --project src/Services/UserService/User.API
dotnet run --project src/Services/OrderService/Order.API
dotnet run --project src/ApiGateway/MiniECommerce.ApiGateway
```

Start **Inventory** before **Order API** (orders reserve stock via gRPC).

### 3. Try the API (via gateway on port 5000)

**Register**

```http
POST http://localhost:5000/api/users/register
Content-Type: application/json

{
  "email": "demo@shop.com",
  "password": "Pass123!",
  "fullName": "Demo User"
}
```

**List products**

```http
GET http://localhost:5000/api/products
```

**Create order** (use `userId` from register response; `productId` 1–3 match seeded inventory)

```http
POST http://localhost:5000/api/orders
Content-Type: application/json

{
  "userId": "<your-user-guid>",
  "items": [
    { "productId": 1, "quantity": 2, "price": 29.99 }
  ]
}
```

Swagger UI (per service): `http://localhost:5001/swagger`, `5002/swagger`, `5003/swagger`.

## API Endpoints

### User Service

- `POST /api/users/register`
- `POST /api/users/login`
- `GET /api/users/{id}` (requires JWT)

### Product Service

- `GET /api/products?search=&category=`
- `GET /api/products/{id}`
- `POST /api/products`
- `PUT /api/products/{id}`
- `PATCH /api/products/{id}/stock`
- `DELETE /api/products/{id}`

### Order Service

- `POST /api/orders`
- `GET /api/orders/{id}`
- `GET /api/orders/user/{userId}`

### Inventory (gRPC)

Defined in `src/Shared/MiniECommerce.Contracts/Protos/inventory.proto`:

- `CheckStock`
- `ReserveStock`
- `ReduceStock`

## Project Structure

```
src/
  ApiGateway/
  Shared/MiniECommerce.Contracts/
  Services/
    UserService/     (Domain, Application, Infrastructure, API)
    ProductService/
    OrderService/
    InventoryService/
```

## Learning Roadmap (from spec)

1. **Phase 1** — REST + PostgreSQL (Product, User) ✅
2. **Phase 2** — gRPC Inventory + Order integration ✅
3. **Phase 3** — GraphQL aggregation (future)
4. **Phase 4** — Dockerize all APIs (DB only in compose today)
5. **Phase 5** — Kafka events (future)

## YARP API Gateway

All public REST traffic goes through **YARP** (`MiniECommerce.ApiGateway`). Routes are defined in `src/ApiGateway/MiniECommerce.ApiGateway/yarp.json`:

| Route | Backend |
|-------|---------|
| `/api/users/*` | User API → `http://localhost:5001` |
| `/api/products/*` | Product API → `http://localhost:5002` |
| `/api/orders/*` | Order API → `http://localhost:5003` |

Inventory gRPC (`:5004`) stays internal — Order Service calls it directly, not via the gateway.

Edit `yarp.Development.json` to change destination URLs per environment.

Gateway endpoints:

- `GET /` — route map and gateway info
- `GET /health` — gateway health check

## Package management

NuGet versions are centralized in `Directory.Packages.props` (Central Package Management).

```bash
# Check vulnerabilities
dotnet list package --vulnerable --include-transitive

# Check outdated packages
dotnet list package --outdated
```

## Build

```bash
dotnet build MiniECommerce.sln
```
