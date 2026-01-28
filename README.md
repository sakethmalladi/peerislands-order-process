# Order Processing System

A .NET 8 REST API for managing orders through their lifecycle, from creation to delivery. Built with clean architecture, Entity Framework Core, and MySQL.

## Prerequisites

- .NET 8 SDK
- MySQL Server

## Getting Started

Clone the repository and restore dependencies:

```
dotnet restore
```

Update the connection string in appsettings.json if your MySQL setup differs from the default:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=OrderProcessingDb;User=root;Password=;"
}
```

The database and tables are created automatically on startup.

Run the API:

```
dotnet run --project src/OrderProcessing.API
```

The server starts at `http://localhost:5064`. Swagger UI is available at `/swagger` in development mode.

## API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| POST | /api/orders | Create a new order |
| GET | /api/orders | List all orders (optional `?status=` filter) |
| GET | /api/orders/{id} | Get a single order |
| PUT | /api/orders/{id}/status | Update order status |
| POST | /api/orders/{id}/cancel | Cancel a pending order |

### Create an order

```
POST /api/orders
Content-Type: application/json

{
  "customerId": "customer-1",
  "items": [
    {
      "productId": "product-1",
      "quantity": 2,
      "unitPrice": 29.99
    }
  ]
}
```

### Update order status

```
PUT /api/orders/{id}/status
Content-Type: application/json

{
  "status": "PROCESSING"
}
```

## Order Status Flow

Orders follow a strict state machine:

```
PENDING --> PROCESSING --> SHIPPED --> DELIVERED
   |
   +--> CANCELLED
```

Only valid transitions are allowed. `DELIVERED` and `CANCELLED` are terminal states.

## Background Processing

A background job runs every 5 minutes and automatically moves all `PENDING` orders to `PROCESSING` status.

## Project Structure

```
src/
  OrderProcessing.Domain/           Domain entities, enums, interfaces
  OrderProcessing.Application/      Business logic and service layer
  OrderProcessing.Infrastructure/   EF Core data access, repository, background jobs
  OrderProcessing.API/              Controllers, DTOs, middleware, startup

tests/
  OrderProcessing.Tests/            xUnit tests covering creation, status
                                    transitions, cancellation, and background processing
```

The project follows clean architecture. Dependencies point inward -- the domain layer has no external dependencies, and the API layer sits at the outer edge.

## Running Tests

```
dotnet test
```

Tests use the EF Core in-memory provider, so no database is needed to run them.