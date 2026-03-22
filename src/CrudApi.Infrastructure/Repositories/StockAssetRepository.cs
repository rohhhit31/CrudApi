using CrudApi.Domain.Entities;
using CrudApi.Domain.Interfaces;
using CrudApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrudApi.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IStockAssetRepository"/>.
/// </summary>
public class StockAssetRepository : IStockAssetRepository
{
    private readonly AppDbContext _context;

    public StockAssetRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<StockAsset>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.StockAssets
            .AsNoTracking()
            .OrderByDescending(a => a.AddedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<StockAsset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.StockAssets.FindAsync(new object[] { id }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddAsync(StockAsset asset, CancellationToken cancellationToken = default)
    {
        await _context.StockAssets.AddAsync(asset, cancellationToken);
    }

    /// <inheritdoc />
    public void Update(StockAsset asset)
    {
        _context.StockAssets.Update(asset);
    }

    /// <inheritdoc />
    public void Delete(StockAsset asset)
    {
        _context.StockAssets.Remove(asset);
    }

    /// <inheritdoc />
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
