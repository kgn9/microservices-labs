using Products.Models.Entities;
using Products.Models.Queries;

namespace Products.Contracts;

public interface IOrderService
{
    Task<Order> CreateOrder(string createdBy);

    Task AddProductToOrder(long orderId, long productId);

    Task RemoveProductFromOrder(long orderId, long productId);

    Task ProcessOrder(long orderId);

    Task CompleteOrder(long orderId);

    Task CancelOrder(long orderId);

    IAsyncEnumerable<Order> QueryOrdersAsync(OrderQuery query);

    IAsyncEnumerable<HistoryItem> SearchOrderHistory(HistoryItemQuery query);

    IAsyncEnumerable<Item> SearchItems(ItemQuery query);
}
