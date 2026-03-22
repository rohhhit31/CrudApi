using CrudApi.Domain.Enums;

namespace CrudApi.Application.DTOs;

/// <summary>
/// Request payload for updating an existing stock asset.
/// </summary>
public sealed record UpdateAssetRequest(
    string TickerSymbol,
    string CompanyName,
    decimal PurchasePrice,
    decimal TargetPrice,
    AssetType AssetType);
