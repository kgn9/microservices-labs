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
    private const int IdPlaceholder = 0;
    private const int CursorAtStart = 0;
    private const int SingleItemPageSize = 1;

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

    public async Task AddProductToOrder(long orderId, long productId, int quantity, CancellationToken cancellationToken)
    {
        Item item = new(IdPlaceholder, orderId, productId, quantity);

        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        OrderQuery orderQuery = new([orderId], null, null, CursorAtStart, SingleItemPageSize);
        Order? order = await _orderReposotiry
            .QueryOrdersAsync(orderQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (order is null || order.State != OrderState.Created)
            return;

        item = await _itemRepository.AddItemAsync(item, cancellationToken);
        HistoryItemAddedPayload payload = new(productId);
        await AddHistoryRecord(item.OrderId, OrderHistoryItemKind.ItemAdded, payload, cancellationToken);

        transaction.Complete();
    }

    public async Task CancelOrder(long orderId, CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        OrderQuery query = new([orderId], null, null, 0, SingleItemPageSize);

        Order? order = await _orderReposotiry
            .QueryOrdersAsync(query, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (order is null || order.State != OrderState.Created)
            return;

        await _orderReposotiry.ChangeOrderStatus(orderId, OrderState.Canceled, cancellationToken);
        HistoryStateChangedPayload payload = new(OrderState.Canceled);
        await AddHistoryRecord(orderId, OrderHistoryItemKind.StateChanged, payload, cancellationToken);

        transaction.Complete();
    }

    public async Task CompleteOrder(long orderId, CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _orderReposotiry.ChangeOrderStatus(orderId, OrderState.Completed, cancellationToken);
        HistoryStateChangedPayload payload = new(OrderState.Completed);
        await AddHistoryRecord(orderId, OrderHistoryItemKind.StateChanged, payload, cancellationToken);

        transaction.Complete();
    }

    public async Task<Order> CreateOrder(string createdBy, CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        Order order = new(IdPlaceholder, OrderState.Created, DateTime.Now, createdBy);

        order = await _orderReposotiry.CreateOrderAsync(order, cancellationToken);
        HistoryOrderCreatedPayload payload = new(order.CreatedBy);

        await AddHistoryRecord(order.Id, OrderHistoryItemKind.Created, payload, cancellationToken);

        transaction.Complete();

        return order;
    }

    public async Task ProcessOrder(long orderId, CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _orderReposotiry.ChangeOrderStatus(orderId, OrderState.Processing, cancellationToken);
        HistoryStateChangedPayload payload = new(OrderState.Processing);
        await AddHistoryRecord(orderId, OrderHistoryItemKind.StateChanged, payload, cancellationToken);

        transaction.Complete();
    }

    public async Task RemoveProductFromOrder(long orderId, long productId, CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        OrderQuery orderQuery = new([orderId], null, null, CursorAtStart, SingleItemPageSize);
        Order? order = await _orderReposotiry
            .QueryOrdersAsync(orderQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (order is null || order.State != OrderState.Created)
            return;

        ItemQuery itemQuery = new([orderId], [productId], null, CursorAtStart, SingleItemPageSize);
        Item? item = await _itemRepository.QueryItems(itemQuery, cancellationToken).SingleOrDefaultAsync(cancellationToken);

        if (item is null)
            return;

        await _itemRepository.RemoveItemAsync(item.Id, cancellationToken);
        HistoryItemRemovedPayload payload = new(productId);
        await AddHistoryRecord(orderId, OrderHistoryItemKind.ItemRemoved, payload, cancellationToken);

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

    public async Task AddHistoryRecord(
        long orderId,
        OrderHistoryItemKind kind,
        IHistoryItemPayload payload,
        CancellationToken cancellationToken)
    {
        await _orderHistoryRepository.AddRecordAsync(orderId, kind, payload, cancellationToken);
    }
}