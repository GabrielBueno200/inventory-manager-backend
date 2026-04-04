using InventoryManager.Infrastructure.Seed;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace InventoryManager.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static async Task SeedAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        await StockParameterSeed.EnsureAsync(database);
    }
}
