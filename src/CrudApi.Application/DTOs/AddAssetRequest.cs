using CrudApi.Domain.Enums;

namespace CrudApi.Application.DTOs;

/// <summary>
/// Request payload for adding a new stock asset.
/// </summary>
public sealed record AddAssetRequest(
    string TickerSymbol,
    string CompanyName,
    decimal PurchasePrice,
    decimal TargetPrice,
    AssetType AssetType);
