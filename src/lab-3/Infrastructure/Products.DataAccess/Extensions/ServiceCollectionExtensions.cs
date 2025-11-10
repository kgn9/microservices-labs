using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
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
        string? connStr = configuration.GetSection("AppSettings")["ConnectionString"];
        Console.WriteLine(connStr ?? "Connection is null on Migrations");

        services
            .AddFluentMigratorCore()
            .ConfigureRunner(runner => runner
                .AddPostgres()
                .WithGlobalConnectionString(configuration.GetSection("AppSettings")["ConnectionString"])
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

    public static IServiceCollection AddConnection(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(provider =>
        {
            IOptions<Connection> options = provider.GetRequiredService<IOptions<Connection>>();
            Connection connection = options.Value;

            var builder = new NpgsqlDataSourceBuilder(configuration.GetSection("AppSettings")["ConnectionString"]);
            builder.MapEnum<OrderHistoryItemKind>(pgName: "order_history_item_kind");
            builder.MapEnum<OrderState>(pgName: "order_state");

            return builder.Build();
        });

        services.AddScoped(provider =>
            provider.GetRequiredService<NpgsqlDataSource>().CreateConnection());

        return services;
    }
}
