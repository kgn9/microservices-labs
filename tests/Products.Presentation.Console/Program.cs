using ConfigLoader.Extensions;
using ConfigProvider;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Products.Application.Extensions;
using Products.Contracts;
using Products.DataAccess.Extensions;
using Products.Models.Entities;
using Products.Models.Queries;
using Products.Presentation.Console;

HostApplicationBuilder builder = Host.CreateApplicationBuilder();

var configProvider = new CustomConfigurationProvider();

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Configuration.AddCustomConfig(configProvider);

builder.Services.Configure<Config>(builder.Configuration);
builder.Services.AddRefitLoader(builder.Configuration);
builder.Services.AddSingleton(configProvider);
builder.Services.AddConfigUpdater(builder.Configuration);

builder.Services.AddMigrations();
builder.Services.AddConnection(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddServices();
builder.Services.AddLogging();
builder.Logging.AddConsole();

ServiceProvider provider = builder.Services.BuildServiceProvider();

await provider.MigrationsUp();

IHost app = builder.Build();

CancellationTokenSource cancellationTokenSource = new();
CancellationToken cancellationToken = cancellationTokenSource.Token;

IProductService productService = app.Services.GetRequiredService<IProductService>();
Product book = await productService.CreateProduct("book", 500, cancellationToken);
Product keyboard = await productService.CreateProduct("keyboard", 4000, cancellationToken);
Product earbuds = await productService.CreateProduct("earbuds", 3000, cancellationToken);

IOrderService orderService = app.Services.GetRequiredService<IOrderService>();
Order order = await orderService.CreateOrder("Test app", cancellationToken);
await orderService.AddProductToOrder(order.Id, book.Id, cancellationToken);
await orderService.AddProductToOrder(order.Id, keyboard.Id, cancellationToken);
await orderService.AddProductToOrder(order.Id, earbuds.Id, cancellationToken);

ItemQuery itemQuery = new([], [], null, 0, 200);
IAsyncEnumerable<Item> orderItems = orderService.SearchItems(itemQuery, cancellationToken);

await orderService.RemoveProductFromOrder(order.Id, book.Id, cancellationToken);

await orderService.ProcessOrder(order.Id, cancellationToken);
await orderService.CompleteOrder(order.Id, cancellationToken);

HistoryItemQuery query = new([order.Id], null, 0, 200);
IAsyncEnumerable<HistoryItem> items = orderService.SearchOrderHistory(query, cancellationToken);

await foreach (HistoryItem item in items)
{
    string historyRecord = $"""
    Record: {item.Id}
        Order: {item.OrderId}
        Kind:  {item.Kind.ToString()}
    """;

    Console.WriteLine(historyRecord);
}

await app.RunAsync();