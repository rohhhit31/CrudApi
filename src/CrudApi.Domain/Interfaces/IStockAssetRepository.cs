using CrudApi.Domain.Entities;

namespace CrudApi.Domain.Interfaces;

/// <summary>
/// Repository contract for <see cref="StockAsset"/> persistence operations.
/// </summary>
public interface IStockAssetRepository
{
    /// <summary>Retrieves all stock assets.</summary>
    Task<IReadOnlyList<StockAsset>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Retrieves a stock asset by its unique identifier.</summary>
    Task<StockAsset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Adds a new stock asset.</summary>
    Task AddAsync(StockAsset asset, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing stock asset.</summary>
    void Update(StockAsset asset);

    /// <summary>Deletes a stock asset.</summary>
    void Delete(StockAsset asset);

    /// <summary>Persists all pending changes to the data store.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
