using Grpc.Core;
using Products.Api.Contracts;
using Products.Contracts;
using Products.Models.Entities;

namespace Products.Presentation.Grpc.Controllers;

public class OrderController : OrderService.OrderServiceBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public override async Task<CreateOrderResponse> CreateOrder(
        CreateOrderRequest request,
        ServerCallContext context)
    {
        Order order = await _orderService.CreateOrder(request.CreatedBy);
        return new CreateOrderResponse(
            order.Id,
            order.State,
            order.CreatedAt,
            order.CreateBy);
    }

    public override async Task<AddProductToOrderResponse> AddProductToOrder(
        AddProductToOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.AddProductToOrder(request.OrderId, request.ProductId);

        return new AddProductToOrderResponse();
    }

    public override async Task<CancelOrderResponse> CancelOrder(
        CancelOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.CancelOrder(request.OrderId);

        return new CancelOrderResponse();
    }

    public override async Task<CompleteOrderResponse> CompleteOrder(
        CompleteOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.CompleteOrder(request.OrderId);

        return new CompleteOrderResponse();
    }

    public override async Task<RemoveProductFromOrderResponse> RemoveProductFromOrder(
        RemoveProductFromOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.RemoveProductFromOrder(request.OrderId, request.ProductId);

        return new RemoveProductFromOrderResponse();
    }

    public override async Task<StartProcessingOrderResponse> StartProcessingOrder(
        StartProcessingOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.ProcessOrder(request.OrderId);

        return new StartProcessingOrderResponse();
    }

    public override async Task<SearchHistoryResponse> SearchHistory(
        SearchHistoryRequest request,
        ServerCallContext context)
    {
        await _orderService.SearchOrderHistory(request.OrderId);

        return new SearchHistoryResponse();
    }
}
