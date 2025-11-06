using Products.Models.Entities;
using System.Numerics;

namespace Products.Contracts;

public interface IOrderService
{
    Task<Order> CreateOrder(string createdBy);

    Task AddProductToOrder(BigInteger orderId, BigInteger productId);

    Task RemoveProductFromOrder(BigInteger orderId, BigInteger productId);

    Task ProcessOrder(BigInteger orderId);

    Task CompleteOrder(BigInteger orderId);

    Task CancelOrder(BigInteger orderId);

    Task SearchOrderHistory(BigInteger orderId);
}
