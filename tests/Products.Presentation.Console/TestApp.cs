using Products.Contracts;
using Products.Models.Entities;
using Products.Models.Queries;

namespace Products.Presentation.Console;

public class TestApp
{
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;

    public TestApp(IProductService productService, IOrderService orderService)
    {
        _productService = productService;
        _orderService = orderService;
    }

    public async Task<IAsyncEnumerable<HistoryItem>> RunTestAsync()
    {
        CancellationTokenSource cancellationTokenSource = new();
        CancellationToken cancellationToken = cancellationTokenSource.Token;

        Product book = await _productService.CreateProduct("book", 500, cancellationToken);
        Product keyboard = await _productService.CreateProduct("keyboard", 4000, cancellationToken);
        Product earbuds = await _productService.CreateProduct("earbuds", 3000, cancellationToken);

        Order order = await _orderService.CreateOrder("Test app", cancellationToken);
        await _orderService.AddProductToOrder(order.Id, book.Id, cancellationToken);
        await _orderService.AddProductToOrder(order.Id, keyboard.Id, cancellationToken);
        await _orderService.AddProductToOrder(order.Id, earbuds.Id, cancellationToken);

        ItemQuery itemQuery = new([], [], null, 0, 200);
        IAsyncEnumerable<Item> orderItems = _orderService.SearchItems(itemQuery, cancellationToken);

        await _orderService.RemoveProductFromOrder(order.Id, book.Id, cancellationToken);

        await _orderService.ProcessOrder(order.Id, cancellationToken);
        await _orderService.CompleteOrder(order.Id, cancellationToken);

        HistoryItemQuery query = new([order.Id], null, 0, 200);

        return _orderService.SearchOrderHistory(query, cancellationToken);
    }
}
