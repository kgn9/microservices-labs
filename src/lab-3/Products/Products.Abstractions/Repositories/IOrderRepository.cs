using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Queries;

namespace Products.Abstractions.Repositories;

public interface IOrderRepository
{
    Task<Order> CreateOrderAsync(Order order, CancellationToken cancellationToken);

    IAsyncEnumerable<Order> QueryOrdersAsync(
        OrderQuery query, CancellationToken cancellationToken);

    Task<Order> ChangeOrderStatus(long orderId, OrderState newState, CancellationToken cancellationToken);
}
