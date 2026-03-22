using CrudApi.Domain.Enums;

namespace CrudApi.Application.DTOs;

/// <summary>
/// Response payload representing a stock asset.
/// </summary>
public sealed record AssetResponse(
    Guid Id,
    string TickerSymbol,
    string CompanyName,
    decimal PurchasePrice,
    decimal TargetPrice,
    AssetType AssetType,
    DateTimeOffset AddedAt);
