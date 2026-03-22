# CrudApi – Stock Asset Management Web API

A production-ready CRUD Web API built with **ASP.NET Core (.NET 9)** following **Clean Architecture** principles. It demonstrates industry best practices including the Repository Pattern, CQRS via MediatR, FluentValidation, AutoMapper, Serilog structured logging, global exception handling, and Swagger/OpenAPI documentation.

---

## Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [Prerequisites](#prerequisites)
3. [Getting Started](#getting-started)
4. [Project Structure](#project-structure)
5. [API Endpoints](#api-endpoints)
6. [Database Migrations](#database-migrations)

---

## Architecture Overview

The solution follows the **Clean Architecture** pattern with four layers. Dependencies flow **inward only** — outer layers reference inner layers, never the reverse.

```
┌─────────────────────────────────────────────────────┐
│                    API / Presentation                │
│   Controllers · Middleware · Program.cs · Swagger    │
├─────────────────────────────────────────────────────┤
│                    Infrastructure                    │
│       EF Core DbContext · Repository Impls           │
├─────────────────────────────────────────────────────┤
│                     Application                      │
│ CQRS (MediatR) · DTOs · Validators · AutoMapper      │
├─────────────────────────────────────────────────────┤
│                       Domain                         │
│       Entities · Interfaces · Enums · Exceptions      │
└─────────────────────────────────────────────────────┘
```

| Layer | Purpose |
|---|---|
| **Domain** | Core business entities, enums, repository interfaces, and custom exceptions. Zero external dependencies. |
| **Application** | Use-case orchestration via MediatR (CQRS), DTO definitions, FluentValidation rules, and AutoMapper profiles. |
| **Infrastructure** | EF Core `DbContext`, repository implementations, and any external service integrations. |
| **API** | ASP.NET Core controllers, global exception middleware, Serilog configuration, Swagger setup, and DI wiring. |

### Key Design Patterns

- **Repository Pattern** – abstracts data access behind `IStockAssetRepository`.
- **CQRS** – commands and queries are separated via MediatR handlers.
- **Validation Pipeline** – a `ValidationBehavior<T>` MediatR pipeline runs FluentValidation rules before every handler.
- **Global Exception Handling** – a middleware converts exceptions into standardized RFC-7807 `ProblemDetails` responses.

---

## Prerequisites

| Tool | Version |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 9.0 or later |
| IDE (recommended) | Visual Studio 2022+ / VS Code / JetBrains Rider |

---

## Getting Started

### 1. Clone the repository

```bash
git clone <repository-url>
cd CrudApi
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Build the solution

```bash
dotnet build
```

### 4. Run the API

```bash
dotnet run --project src/CrudApi.Api
```

The API will start and you will see Serilog output in the console. Open your browser at:

```
http://localhost:5000
```

Swagger UI is served at the root URL in Development mode. You can also use HTTPS:

```
https://localhost:5001
```

---

## Project Structure

```
CrudApi/
├── CrudApi.sln
├── README.md
└── src/
    ├── CrudApi.Domain/
    │   ├── Entities/
    │   │   └── StockAsset.cs
    │   ├── Enums/
    │   │   └── AssetType.cs
    │   ├── Exceptions/
    │   │   └── NotFoundException.cs
    │   └── Interfaces/
    │       └── IStockAssetRepository.cs
    ├── CrudApi.Application/
    │   ├── Behaviors/
    │   │   └── ValidationBehavior.cs
    │   ├── DTOs/
    │   │   ├── AddAssetRequest.cs
    │   │   ├── UpdateAssetRequest.cs
    │   │   └── AssetResponse.cs
    │   ├── Features/Assets/
    │   │   ├── Commands/
    │   │   │   ├── CreateAssetCommand.cs
    │   │   │   ├── CreateAssetCommandHandler.cs
    │   │   │   ├── UpdateAssetCommand.cs
    │   │   │   ├── UpdateAssetCommandHandler.cs
    │   │   │   ├── DeleteAssetCommand.cs
    │   │   │   └── DeleteAssetCommandHandler.cs
    │   │   └── Queries/
    │   │       ├── GetAllAssetsQuery.cs
    │   │       ├── GetAllAssetsQueryHandler.cs
    │   │       ├── GetAssetByIdQuery.cs
    │   │       └── GetAssetByIdQueryHandler.cs
    │   ├── Mappings/
    │   │   └── AssetMappingProfile.cs
    │   ├── Validators/
    │   │   ├── AddAssetRequestValidator.cs
    │   │   └── UpdateAssetRequestValidator.cs
    │   └── DependencyInjection.cs
    ├── CrudApi.Infrastructure/
    │   ├── Persistence/
    │   │   └── AppDbContext.cs
    │   ├── Repositories/
    │   │   └── StockAssetRepository.cs
    │   └── DependencyInjection.cs
    └── CrudApi.Api/
        ├── Controllers/
        │   └── StockAssetsController.cs
        ├── Middleware/
        │   └── GlobalExceptionHandlerMiddleware.cs
        └── Program.cs
```

---

## API Endpoints

Base URL: `http://localhost:5000/api/stockassets`

### GET `/api/stockassets`

Returns all stock assets.

**Response** `200 OK`
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "tickerSymbol": "AAPL",
    "companyName": "Apple Inc.",
    "purchasePrice": 178.50,
    "targetPrice": 220.00,
    "assetType": "Equity",
    "addedAt": "2026-03-22T07:00:00+00:00"
  }
]
```

---

### GET `/api/stockassets/{id}`

Returns a single asset by GUID.

**Response** `200 OK`
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "tickerSymbol": "AAPL",
  "companyName": "Apple Inc.",
  "purchasePrice": 178.50,
  "targetPrice": 220.00,
  "assetType": "Equity",
  "addedAt": "2026-03-22T07:00:00+00:00"
}
```

**Response** `404 Not Found`
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Resource Not Found",
  "status": 404,
  "detail": "Entity \"StockAsset\" (3fa85f64-0000-0000-0000-000000000000) was not found."
}
```

---

### POST `/api/stockassets`

Creates a new stock asset.

**Request Body**
```json
{
  "tickerSymbol": "MSFT",
  "companyName": "Microsoft Corporation",
  "purchasePrice": 420.75,
  "targetPrice": 500.00,
  "assetType": "Equity"
}
```

**Response** `201 Created`
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "tickerSymbol": "MSFT",
  "companyName": "Microsoft Corporation",
  "purchasePrice": 420.75,
  "targetPrice": 500.00,
  "assetType": "Equity",
  "addedAt": "2026-03-22T07:05:00+00:00"
}
```

**Response** `400 Bad Request` (validation failure)
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Validation Failed",
  "status": 400,
  "detail": "One or more validation errors occurred.",
  "errors": {
    "TickerSymbol": ["TickerSymbol must be uppercase."],
    "PurchasePrice": ["PurchasePrice must be greater than zero."]
  }
}
```

---

### PUT `/api/stockassets/{id}`

Updates an existing stock asset.

**Request Body**
```json
{
  "tickerSymbol": "MSFT",
  "companyName": "Microsoft Corporation",
  "purchasePrice": 425.00,
  "targetPrice": 510.00,
  "assetType": "Equity"
}
```

**Response** `200 OK` – returns the updated asset.

---

### DELETE `/api/stockassets/{id}`

Deletes a stock asset.

**Response** `204 No Content`

---

## Database Migrations

The project currently uses the **EF Core In-Memory database** for easy development and testing. No migrations are needed for the InMemory provider.

### Switching to SQL Server or PostgreSQL

1. **Install the EF Core provider package** in the `CrudApi.Infrastructure` project:

   ```bash
   # SQL Server
   dotnet add src/CrudApi.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer

   # PostgreSQL
   dotnet add src/CrudApi.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
   ```

2. **Update `Infrastructure/DependencyInjection.cs`** to use the new provider:

   ```csharp
   // SQL Server
   services.AddDbContext<AppDbContext>(options =>
       options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

   // PostgreSQL
   services.AddDbContext<AppDbContext>(options =>
       options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
   ```

3. **Add a connection string** to `appsettings.json`:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=CrudApiDb;Trusted_Connection=True;"
     }
   }
   ```

4. **Install the EF Core CLI tools** (if not already installed):

   ```bash
   dotnet tool install --global dotnet-ef
   ```

5. **Create and apply migrations**:

   ```bash
   # Create the initial migration
   dotnet ef migrations add InitialCreate --project src/CrudApi.Infrastructure --startup-project src/CrudApi.Api

   # Apply migrations to the database
   dotnet ef database update --project src/CrudApi.Infrastructure --startup-project src/CrudApi.Api
   ```

---

## License

This project is provided as a learning reference. Feel free to use and adapt it.
