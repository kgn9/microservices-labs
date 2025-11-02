using System.Numerics;

namespace Products.Contracts;

public interface IOrderService
{
    void CreateOrder(string createdBy);

    void AddProductToOrder(BigInteger orderId, BigInteger productId);

    void RemoveProductFromOrder(BigInteger orderId, BigInteger productId);

    void OrderToWork(BigInteger orderId);

    void CompleteOrder(BigInteger orderId);

    void CancellOrder(BigInteger orderId);

    void SearchOrderHistory(BigInteger orderId);
}
