using Products.Abstractions.Repositories;
using Products.Contracts;
using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Payloads;
using Products.Models.Queries;
using System.Runtime.CompilerServices;
using System.Transactions;

namespace Products.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderReposotiry;
    private readonly IItemRepository _itemRepository;
    private readonly IOrderHistoryRepository _orderHistoryRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IItemRepository itemRepository,
        IOrderHistoryRepository orderHistoryRepository)
    {
        _orderReposotiry = orderRepository;
        _itemRepository = itemRepository;
        _orderHistoryRepository = orderHistoryRepository;
    }

    public async Task AddProductToOrder(long orderId, long productId, CancellationToken cancellationToken)
    {
        Item item = new(0, orderId, productId, 1);

        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        item = await _itemRepository.AddItemAsync(item, cancellationToken);
        HistoryItemAddedPayload payload = new(productId);
        await _orderHistoryRepository.AddRecordAsync(item.OrderId, OrderHistoryItemKind.ItemAdded, payload, cancellationToken);

        transaction.Complete();
    }

    public async Task CancelOrder(long orderId, CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _orderReposotiry.ChangeOrderStatus(orderId, OrderState.Canceled, cancellationToken);
        HistoryStateChangedPayload payload = new(OrderState.Canceled);
        await _orderHistoryRepository.AddRecordAsync(orderId, OrderHistoryItemKind.StateChanged, payload, cancellationToken);

        transaction.Complete();
    }

    public async Task CompleteOrder(long orderId, CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _orderReposotiry.ChangeOrderStatus(orderId, OrderState.Completed, cancellationToken);
        HistoryStateChangedPayload payload = new(OrderState.Completed);
        await _orderHistoryRepository.AddRecordAsync(orderId, OrderHistoryItemKind.StateChanged, payload, cancellationToken);

        transaction.Complete();
    }

    public async Task<Order> CreateOrder(string createdBy, CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        Order order = new(0, OrderState.Created, DateTime.Now, createdBy);

        order = await _orderReposotiry.CreateOrderAsync(order, cancellationToken);
        HistoryOrderCreatedPayload payload = new(order.CreatedBy);

        await _orderHistoryRepository.AddRecordAsync(order.Id, OrderHistoryItemKind.Created, payload, cancellationToken);

        transaction.Complete();

        return order;
    }

    public async Task ProcessOrder(long orderId, CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _orderReposotiry.ChangeOrderStatus(orderId, OrderState.Processing, cancellationToken);
        HistoryStateChangedPayload payload = new(OrderState.Processing);
        await _orderHistoryRepository.AddRecordAsync(orderId, OrderHistoryItemKind.StateChanged, payload, cancellationToken);

        transaction.Complete();
    }

    public async Task RemoveProductFromOrder(long orderId, long productId, CancellationToken cancellationToken)
    {
        long[] orders = new long[] { orderId };
        long[] products = new long[] { productId };
        ItemQuery query = new(orders, products, null, Cursor: 0, PageSize: 1);

        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        CancellationTokenSource source = new();
        Item[] items = await _itemRepository.QueryItems(query, source.Token).ToArrayAsync();

        if (items.Length > 0)
        {
            Item item = items[0];
            await _itemRepository.RemoveItemAsync(item.Id, cancellationToken);
            HistoryItemRemovedPayload payload = new(productId);
            await _orderHistoryRepository.AddRecordAsync(orderId, OrderHistoryItemKind.ItemRemoved, payload, cancellationToken);
        }

        transaction.Complete();
    }

    public async IAsyncEnumerable<Order> QueryOrdersAsync(
        OrderQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        IAsyncEnumerable<Order> orders = _orderReposotiry.QueryOrdersAsync(query, cancellationToken);

        await foreach (Order order in orders)
        {
            yield return order;
        }
    }

    public async IAsyncEnumerable<HistoryItem> SearchOrderHistory(
        HistoryItemQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        IAsyncEnumerable<HistoryItem> historyItems = _orderHistoryRepository.QueryHistoryItems(query, cancellationToken);

        await foreach (HistoryItem item in historyItems)
        {
            yield return item;
        }
    }

    public async IAsyncEnumerable<Item> SearchItems(ItemQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        IAsyncEnumerable<Item> items = _itemRepository.QueryItems(query, cancellationToken);

        await foreach (Item item in items)
        {
            yield return item;
        }
    }
}