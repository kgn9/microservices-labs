using Products.Models.Entities;

namespace Products.Contracts;

public interface IOrderService
{
    Task<Order> CreateOrder(string createdBy);

    Task AddProductToOrder(long orderId, long productId);

    Task RemoveProductFromOrder(long orderId, long productId);

    Task ProcessOrder(long orderId);

    Task CompleteOrder(long orderId);

    Task CancelOrder(long orderId);

    IAsyncEnumerable<Order> QueryOrdersAsync(int pageSize);

    IAsyncEnumerable<HistoryItem> SearchOrderHistory(long orderId);
}
