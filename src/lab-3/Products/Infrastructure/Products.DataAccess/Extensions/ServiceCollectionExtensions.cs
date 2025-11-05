using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Products.Abstractions.Repositories;
using Products.DataAccess.Migrations;
using Products.DataAccess.Repositories;
using Products.Models.Enums;

namespace Products.DataAccess.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMigrations(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddFluentMigratorCore()
            .ConfigureRunner(runner => runner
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

    public static IServiceCollection AddConnection(this IServiceCollection services, string connectionString)
    {
        var builder = new NpgsqlDataSourceBuilder(connectionString);
        builder.MapEnum<OrderHistoryItemKind>(pgName: "order_history_item_kind");
        builder.MapEnum<OrderState>(pgName: "order_state");

        NpgsqlDataSource dataSource = builder.Build();

        services.AddSingleton(dataSource);

        services.AddTransient(provider =>
            provider.GetRequiredService<NpgsqlDataSource>().CreateConnection());

        return services;
    }
}
