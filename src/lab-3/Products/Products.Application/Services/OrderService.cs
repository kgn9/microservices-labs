using Products.Abstractions.Repositories;
using Products.Contracts;
using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Payloads;
using Products.Models.Queries;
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

    public async Task AddProductToOrder(long orderId, long productId)
    {
        Item item = new(0, orderId, productId, 1);

        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        item = await _itemRepository.AddItemAsync(item);
        HistoryItemAddedPayload payload = new(item.Id);
        await _orderHistoryRepository.AddRecordAsync(orderId, OrderHistoryItemKind.ItemAdded, payload);

        transaction.Complete();
    }

    public async Task CancelOrder(long orderId)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _orderReposotiry.ChangeOrderStatus(orderId, OrderState.Canceled);
        HistoryStateChangedPayload payload = new(OrderState.Canceled);
        await _orderHistoryRepository.AddRecordAsync(orderId, OrderHistoryItemKind.StateChanged, payload);

        transaction.Complete();
    }

    public async Task CompleteOrder(long orderId)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _orderReposotiry.ChangeOrderStatus(orderId, OrderState.Completed);
        HistoryStateChangedPayload payload = new(OrderState.Completed);
        await _orderHistoryRepository.AddRecordAsync(orderId, OrderHistoryItemKind.StateChanged, payload);

        transaction.Complete();
    }

    public async Task<Order> CreateOrder(string createdBy)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        Order order = await _orderReposotiry.CreateOrderAsync(createdBy);
        HistoryOrderCreatedPayload payload = new(order.CreateBy);

        await _orderHistoryRepository.AddRecordAsync(order.Id, OrderHistoryItemKind.Created, payload);

        transaction.Complete();

        return order;
    }

    public async Task ProcessOrder(long orderId)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _orderReposotiry.ChangeOrderStatus(orderId, OrderState.Processing);
        HistoryStateChangedPayload payload = new(OrderState.Processing);
        await _orderHistoryRepository.AddRecordAsync(orderId, OrderHistoryItemKind.StateChanged, payload);

        transaction.Complete();
    }

    public async Task RemoveProductFromOrder(long orderId, long productId)
    {
        ItemQuery query = new([orderId], [productId], false, 0, 1);

        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        CancellationTokenSource source = new();
        Item item = _itemRepository.QueryItems(query, source.Token).GetAsyncEnumerator().Current;
        item.Deleted = true;
        HistoryItemRemovedPayload payload = new(item.Id);
        await _orderHistoryRepository.AddRecordAsync(orderId, OrderHistoryItemKind.ItemRemoved, payload);

        transaction.Complete();
    }

    public async IAsyncEnumerable<Order> QueryOrdersAsync(int pageSize)
    {
        OrderQuery query = new([], null, null, 0, pageSize);

        CancellationTokenSource source = new();
        IAsyncEnumerable<Order> orders = _orderReposotiry.QueryOrdersAsync(query, source.Token);

        await foreach (Order order in orders)
        {
            yield return order;
        }
    }

    public async IAsyncEnumerable<HistoryItem> SearchOrderHistory(long orderId)
    {
        HistoryItemQuery query = new([orderId], null, 0, 100);

        CancellationTokenSource source = new();
        IAsyncEnumerable<HistoryItem> historyItems = _orderHistoryRepository.QueryHistoryItems(query, source.Token);

        await foreach (HistoryItem item in historyItems)
        {
            string historyRecord = $"""
            Record: {item.Id}
                Order: {item.OrderId}
                Kind:  {item.Kind.ToString()}
            """;

            Console.WriteLine(historyRecord);

            yield return item;
        }
    }
}