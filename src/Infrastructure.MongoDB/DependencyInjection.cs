using InventoryManager.Domain.Interfaces;
using InventoryManager.Infrastructure.ClassMaps;
using InventoryManager.Infrastructure.Repositories;
using InventoryManager.Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace InventoryManager.Infrastructure;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddInfrastructure(IConfiguration configuration)
        {
            AccountClassMap.Register();
            ProductClassMap.Register();
            StockMovementClassMap.Register();
            StockParameterClassMap.Register();

            var settings = configuration.GetSection("MongoDB").Get<MongoDbSettings>()
                ?? throw new InvalidOperationException("MongoDB configuration section is missing.");

            services.AddSingleton<IMongoClient>(_ => new MongoClient(settings.ConnectionString));
            services.AddScoped(sp =>
                sp.GetRequiredService<IMongoClient>().GetDatabase(settings.DatabaseName));

            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IStockMovementRepository, StockMovementRepository>();
            services.AddScoped<IStockParameterRepository, StockParameterRepository>();

            return services;
        }
    }

}
