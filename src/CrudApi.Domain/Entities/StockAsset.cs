using CrudApi.Domain.Enums;

namespace CrudApi.Domain.Entities;

/// <summary>
/// Represents a stock asset held in a portfolio.
/// </summary>
public class StockAsset
{
    /// <summary>Unique identifier for the asset.</summary>
    public Guid Id { get; private set; }

    /// <summary>Ticker symbol (e.g., AAPL, MSFT). Max 5 characters, uppercase.</summary>
    public string TickerSymbol { get; private set; } = string.Empty;

    /// <summary>Full company or asset name.</summary>
    public string CompanyName { get; private set; } = string.Empty;

    /// <summary>The price at which the asset was purchased.</summary>
    public decimal PurchasePrice { get; private set; }

    /// <summary>The target selling price for the asset.</summary>
    public decimal TargetPrice { get; private set; }

    /// <summary>The classification of the asset (Equity, ETF, Crypto).</summary>
    public AssetType AssetType { get; private set; }

    /// <summary>Timestamp when the asset was added to the portfolio.</summary>
    public DateTimeOffset AddedAt { get; private set; }

    // Private constructor for EF Core
    private StockAsset() { }

    /// <summary>
    /// Factory method to create a new <see cref="StockAsset"/>.
    /// </summary>
    public static StockAsset Create(
        string tickerSymbol,
        string companyName,
        decimal purchasePrice,
        decimal targetPrice,
        AssetType assetType)
    {
        return new StockAsset
        {
            Id = Guid.NewGuid(),
            TickerSymbol = tickerSymbol.ToUpperInvariant(),
            CompanyName = companyName,
            PurchasePrice = purchasePrice,
            TargetPrice = targetPrice,
            AssetType = assetType,
            AddedAt = DateTimeOffset.UtcNow
        };
    }

    /// <summary>
    /// Updates the mutable properties of the asset.
    /// </summary>
    public void Update(
        string tickerSymbol,
        string companyName,
        decimal purchasePrice,
        decimal targetPrice,
        AssetType assetType)
    {
        TickerSymbol = tickerSymbol.ToUpperInvariant();
        CompanyName = companyName;
        PurchasePrice = purchasePrice;
        TargetPrice = targetPrice;
        AssetType = assetType;
    }
}
