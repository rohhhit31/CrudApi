using CrudApi.Domain.Interfaces;
using CrudApi.Infrastructure.Persistence;
using CrudApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CrudApi.Infrastructure;

/// <summary>
/// Registers Infrastructure-layer services into the DI container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, string databaseName = "CrudApiDb")
    {
        // Register EF Core with InMemory provider.
        // To swap to SQL Server or PostgreSQL, replace this with:
        //   services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        //   services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase(databaseName));

        // Repositories
        services.AddScoped<IStockAssetRepository, StockAssetRepository>();

        return services;
    }
}
