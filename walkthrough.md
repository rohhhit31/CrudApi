# Walkthrough: StockAsset CRUD Web API

## What Was Built

A complete **Clean Architecture CRUD Web API** for a [StockAsset](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Domain/Entities/StockAsset.cs#8-73) entity, built with ASP.NET Core (.NET 9), following industry best practices.

### Solution Structure

| Layer | Project | Key Files |
|---|---|---|
| **Domain** | `CrudApi.Domain` | [StockAsset](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Domain/Entities/StockAsset.cs#8-73) entity, `AssetType` enum, [IStockAssetRepository](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Domain/Interfaces/IStockAssetRepository.cs#8-28), [NotFoundException](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Domain/Exceptions/NotFoundException.cs#6-13) |
| **Application** | `CrudApi.Application` | DTOs, AutoMapper profile, FluentValidation validators, 5 MediatR CQRS handlers, [ValidationBehavior](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Application/Behaviors/ValidationBehavior.cs#12-48) pipeline |
| **Infrastructure** | `CrudApi.Infrastructure` | [AppDbContext](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Infrastructure/Persistence/AppDbContext.cs#11-12) (EF Core InMemory), [StockAssetRepository](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Infrastructure/Repositories/StockAssetRepository.cs#11-59) |
| **API** | `CrudApi.Api` | [StockAssetsController](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Api/Controllers/StockAssetsController.cs#19-23), [GlobalExceptionHandlerMiddleware](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Api/Middleware/GlobalExceptionHandlerMiddleware.cs#13-80), [Program.cs](file:///c:/Learning/dotnet/CrudApi/src/CrudApi.Api/Program.cs) (Serilog + Swagger) |

### NuGet Packages

MediatR 14.1.0 · FluentValidation 12.1.1 · AutoMapper 16.1.1 · EF Core 9.0.14 (InMemory) · Serilog.AspNetCore 10.0.0 · Swashbuckle.AspNetCore 6.9.0

---

## Build Verification

```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

---

## Endpoint Smoke Test

The API was launched and tested through Swagger UI at `http://localhost:5000`.

### POST `/api/StockAssets` → **201 Created**

![POST response — 201 Created with full StockAsset JSON](C:/Users/Rohit/.gemini/antigravity/brain/d82bf4b0-9c41-4be7-88df-1db1a36b8947/post_response_1774164189903.png)

### GET `/api/StockAssets` → **200 OK**

![GET response — 200 OK returning array with the created asset](C:/Users/Rohit/.gemini/antigravity/brain/d82bf4b0-9c41-4be7-88df-1db1a36b8947/get_response_1774164221880.png)

### Swagger Smoke Test Recording

![Full Swagger UI smoke test](C:/Users/Rohit/.gemini/antigravity/brain/d82bf4b0-9c41-4be7-88df-1db1a36b8947/swagger_smoke_test_1774163902937.webp)

---

## Files Created

27 source files across 4 projects + 1 README. See [README.md](file:///c:/Learning/dotnet/CrudApi/README.md) for the complete folder tree and API documentation.
