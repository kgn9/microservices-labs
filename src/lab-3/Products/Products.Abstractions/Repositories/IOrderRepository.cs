using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Queries;

namespace Products.Abstractions.Repositories;

public interface IOrderRepository
{
    Task<Order> CreateOrderAsync(string createdBy);

    IAsyncEnumerable<Order> QueryOrdersAsync(
        OrderQuery query, CancellationToken cancellationToken);

    Task<Order> ChangeOrderStatus(long orderId, OrderState state);
}
