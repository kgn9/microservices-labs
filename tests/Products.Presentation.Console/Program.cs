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

builder.Services.AddMigrations(builder.Configuration);
builder.Services.AddConnection(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddServices();
builder.Services.AddLogging();
builder.Logging.AddConsole();

ServiceProvider provider = builder.Services.BuildServiceProvider();

await provider.MigrationsUp();

IHost app = builder.Build();

// ConfigUpdater updater = app.Services.GetRequiredService<ConfigUpdater>();
// await Task.Run(updater.UpdateConfigurationAsync);
IProductService productService = app.Services.GetRequiredService<IProductService>();
Product book = await productService.CreateProduct("book", 500);
Product keyboard = await productService.CreateProduct("keyboard", 4000);
Product earbuds = await productService.CreateProduct("earbuds", 3000);

IOrderService orderService = app.Services.GetRequiredService<IOrderService>();
Order order = await orderService.CreateOrder("Test app");
await orderService.AddProductToOrder(order.Id, book.Id);
await orderService.AddProductToOrder(order.Id, keyboard.Id);
await orderService.AddProductToOrder(order.Id, earbuds.Id);

ItemQuery itemQuery = new([], [], null, 0, 200);
IAsyncEnumerable<Item> orderItems = orderService.SearchItems(itemQuery);

await foreach (Item item in orderItems)
{
    string orderItem = $"""
    ORDER ITEM: {item.Id}
        Order: {item.OrderId}
        Product: {item.ProductId}
    """;

    Console.WriteLine(orderItem);
}

Console.WriteLine($"OrderId: {order.Id}; ProductId: {book.Id}");

await orderService.RemoveProductFromOrder(order.Id, book.Id);

await orderService.ProcessOrder(order.Id);
await orderService.CompleteOrder(order.Id);

HistoryItemQuery query = new([order.Id], null, 0, 200);
IAsyncEnumerable<HistoryItem> items = orderService.SearchOrderHistory(query);

await foreach (HistoryItem item in items)
{
    string historyRecord = $"""
    Record: {item.Id}
        Order: {item.OrderId}
        Kind:  {item.Kind.ToString()}
    """;

    Console.WriteLine(historyRecord);
}

app.Run();