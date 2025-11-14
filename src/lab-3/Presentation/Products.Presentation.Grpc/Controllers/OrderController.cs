using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Grpc.Servers.Order;
using Products.Contracts;
using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Payloads;
using Products.Models.Queries;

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

        return new CreateOrderResponse
        {
            Id = order.Id,
            State = (global::Grpc.Servers.Order.OrderState)order.State,
            CreatedAt = Timestamp.FromDateTime(order.CreatedAt),
            CreatedBy = order.CreatedBy,
        };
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

    public override async Task QueryOrders(
        QueryOrdersRequest request,
        IServerStreamWriter<QueryOrdersResponse> responseStream,
        ServerCallContext context)
    {
        OrderQuery query = new([], null, null, Cursor: 0, (int)request.PageSize);

        IAsyncEnumerable<Order> orders = _orderService.QueryOrdersAsync(query);

        await foreach (Order order in orders)
        {
            var response = new QueryOrdersResponse
            {
                OrderId = order.Id,
                State = (global::Grpc.Servers.Order.OrderState)order.State,
                CreatedAt = Timestamp.FromDateTime(order.CreatedAt),
                CreatedBy = order.CreatedBy,
            };

            await responseStream.WriteAsync(response);
        }
    }

    public override async Task SearchHistory(
        SearchHistoryRequest request,
        IServerStreamWriter<SearchHistoryResponse> responseStream,
        ServerCallContext context)
    {
        HistoryItemQuery query = new([request.OrderId], null, Cursor: 0, request.PageSize);

        IAsyncEnumerable<HistoryItem> items = _orderService.SearchOrderHistory(query);

        await foreach (HistoryItem item in items)
        {
            var response = new SearchHistoryResponse
            {
                Id = item.Id,
                OrderId = item.OrderId,
                CreatedAt = Timestamp.FromDateTime(item.CreatedAt),
            };

            switch (item.Kind)
            {
                case OrderHistoryItemKind.Created:
                {
                    var payload = item.Payload as HistoryOrderCreatedPayload;

                    if (payload is not null)
                    {
                        response.Created = new OrderCreatedHistory
                        {
                            CreatedBy = payload.CreatedBy,
                        };
                    }

                    break;
                }

                case OrderHistoryItemKind.StateChanged:
                {
                    var payload = item.Payload as HistoryStateChangedPayload;

                    if (payload is not null)
                    {
                        response.StatusChanged = new OrderStatusChangedHistory
                        {
                            NewStatus = (global::Grpc.Servers.Order.OrderState)payload.CurrentState,
                        };
                    }

                    break;
                }

                case OrderHistoryItemKind.ItemAdded:
                {
                    var payload = item.Payload as HistoryItemAddedPayload;

                    if (payload is not null)
                    {
                        response.ItemChanged = new OrderItemChangedHistory
                        {
                            ProductId = payload.ItemId,
                        };
                    }

                    break;
                }

                case OrderHistoryItemKind.ItemRemoved:
                {
                    var payload = item.Payload as HistoryItemRemovedPayload;

                    if (payload is not null)
                    {
                        response.ItemChanged = new OrderItemChangedHistory
                        {
                            ProductId = payload.ItemId,
                        };
                    }

                    break;
                }
            }

            await responseStream.WriteAsync(response);
        }
    }

    public override Task<TestMessageResponse> TestMessage(
        TestMessageRequest request,
        ServerCallContext context)
    {
        Console.WriteLine(request.Message);

        return Task.FromResult(new TestMessageResponse
        {
            Message = $"Message revieved by Server:\n\t{request.Message}",
        });
    }
}
