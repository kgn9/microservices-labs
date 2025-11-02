using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Products.Abstractions.Repositories;
using Products.DataAccess.Migrations;
using Products.DataAccess.Repositories;

namespace Products.DataAccess.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMigrations(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
            .AddPostgres()
                .WithGlobalConnectionString(configuration.GetConnectionString("DefaultConnection"))
                .WithMigrationsIn(typeof(IMigrationAssemblyMarker).Assembly));

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderHistoryRepository, OrderHistoryRepository>();
        services.AddScoped<IItemRepository, ItemRepository>();

        return services;
    }
}
