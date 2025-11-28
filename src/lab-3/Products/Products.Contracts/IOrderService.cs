using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Payloads;
using Products.Models.Queries;

namespace Products.Contracts;

public interface IOrderService
{
    Task<Order> CreateOrder(string createdBy, CancellationToken cancellationToken);

    Task AddProductToOrder(long orderId, long productId, int quantity, CancellationToken cancellationToken);

    Task RemoveProductFromOrder(long orderId, long productId, CancellationToken cancellationToken);

    Task ProcessOrder(long orderId, CancellationToken cancellationToken);

    Task CompleteOrder(long orderId, CancellationToken cancellationToken);

    Task CancelOrder(long orderId, CancellationToken cancellationToken);

    IAsyncEnumerable<Order> QueryOrdersAsync(OrderQuery query, CancellationToken cancellationToken);

    IAsyncEnumerable<HistoryItem> SearchOrderHistory(HistoryItemQuery query, CancellationToken cancellationToken);

    IAsyncEnumerable<Item> SearchItems(ItemQuery query, CancellationToken cancellationToken);

    Task AddHistoryRecord(long orderId, OrderHistoryItemKind kind, IHistoryItemPayload payload, CancellationToken cancellationToken);
}
