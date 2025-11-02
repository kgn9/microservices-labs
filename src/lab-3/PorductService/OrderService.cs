using Products.Abstractions.Repositories;
using Products.Contracts;
using System.Numerics;

namespace Products.Application;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderReposotiry;
    private readonly IProductRepository _productRepository;
    private readonly IItemRepository _itemRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IItemRepository itemRepository)
    {
        _orderReposotiry = orderRepository;
        _productRepository = productRepository;
        _itemRepository = itemRepository;
    }

    public void AddProductToOrder(BigInteger orderId, BigInteger productId)
    {
    }

    public void CancellOrder(BigInteger orderId)
    {
    }

    public void CompleteOrder(BigInteger orderId)
    {
    }

    public void CreateOrder(string createdBy)
    {
    }

    public void OrderToWork(BigInteger orderId)
    {
    }

    public void RemoveProductFromOrder(BigInteger orderId, BigInteger productId)
    {
    }

    public void SearchOrderHistory(BigInteger orderId)
    {
    }
}