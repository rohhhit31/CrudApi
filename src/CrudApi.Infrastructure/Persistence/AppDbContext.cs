using CrudApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudApi.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context for the application.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>Stock assets table.</summary>
    public DbSet<StockAsset> StockAssets => Set<StockAsset>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StockAsset>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.TickerSymbol)
                .IsRequired()
                .HasMaxLength(5);

            entity.Property(e => e.CompanyName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.PurchasePrice)
                .HasPrecision(18, 4);

            entity.Property(e => e.TargetPrice)
                .HasPrecision(18, 4);

            entity.Property(e => e.AssetType)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(e => e.AddedAt)
                .IsRequired();
        });
    }
}
