namespace CrudApi.Domain.Enums;

/// <summary>
/// Represents the classification of a stock asset.
/// </summary>
public enum AssetType
{
    /// <summary>Individual company stock.</summary>
    Equity = 0,

    /// <summary>Exchange-Traded Fund.</summary>
    ETF = 1,

    /// <summary>Cryptocurrency.</summary>
    Crypto = 2
}
