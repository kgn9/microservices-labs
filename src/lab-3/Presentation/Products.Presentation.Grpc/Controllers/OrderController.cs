using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Grpc.Servers.Order;
using Microsoft.IdentityModel.Tokens;
using Products.Contracts;
using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Payloads;
using Products.Models.Queries;
using Products.Presentation.Kafka.Producer;

namespace Products.Presentation.Grpc.Controllers;

public class OrderController : OrderCreationService.OrderCreationServiceBase
{
    private readonly IOrderService _orderService;
    private readonly IOrderCreationProducerHandler _kafkaProducerHandler;

    public OrderController(IOrderService orderService, IOrderCreationProducerHandler kafkaProducerHandler)
    {
        _orderService = orderService;
        _kafkaProducerHandler = kafkaProducerHandler;
    }

    public override async Task<CreateOrderResponse> CreateOrder(
        CreateOrderRequest request,
        ServerCallContext context)
    {
        Order order = await _orderService.CreateOrder(request.CreatedBy, context.CancellationToken);

        await _kafkaProducerHandler.OrderCreated(order, context.CancellationToken);

        return new CreateOrderResponse
        {
            Id = order.Id,
            State = MapToOrderStateGrpc(order.State),
            CreatedAt = Timestamp.FromDateTime(order.CreatedAt),
            CreatedBy = order.CreatedBy,
        };
    }

    public override async Task<AddProductToOrderResponse> AddProductToOrder(
        AddProductToOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.AddProductToOrder(request.OrderId, request.ProductId, request.Quantity, context.CancellationToken);

        return new AddProductToOrderResponse();
    }

    public override async Task<CancelOrderResponse> CancelOrder(
        CancelOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.CancelOrder(request.OrderId, context.CancellationToken);

        return new CancelOrderResponse();
    }

    public override async Task<CompleteOrderResponse> CompleteOrder(
        CompleteOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.CompleteOrder(request.OrderId, context.CancellationToken);

        return new CompleteOrderResponse();
    }

    public override async Task<RemoveProductFromOrderResponse> RemoveProductFromOrder(
        RemoveProductFromOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.RemoveProductFromOrder(request.OrderId, request.ProductId, context.CancellationToken);

        return new RemoveProductFromOrderResponse();
    }

    public override async Task<StartProcessingOrderResponse> StartProcessingOrder(
        StartProcessingOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.ProcessOrder(request.OrderId, context.CancellationToken);
        await _kafkaProducerHandler.OrderProcessingStarted(request.OrderId, DateTime.UtcNow, context.CancellationToken);

        return new StartProcessingOrderResponse();
    }

    public override async Task QueryOrders(
        QueryOrdersRequest request,
        IServerStreamWriter<QueryOrdersResponse> responseStream,
        ServerCallContext context)
    {
        OrderQuery query = new(
            request.Ids.ToArray(),
            request.State == OrderStateGrpc.OrderStateUnspecified ? null : MapToOrderState(request.State),
            request.CreatedBy.IsNullOrEmpty() ? null : request.CreatedBy,
            request.Cursor,
            request.PageSize);

        IAsyncEnumerable<Order> orders = _orderService.QueryOrdersAsync(query, context.CancellationToken);

        await foreach (Order order in orders)
        {
            var response = new QueryOrdersResponse
            {
                OrderId = order.Id,
                State = MapToOrderStateGrpc(order.State),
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
        HistoryItemQuery query = new(
            [request.OrderId],
            request.Kind == OrderHistoryItemKindGrpc.OrderHistoryItemKindUnspecified ? null : MapToOrderHistoryItemKind(request.Kind),
            request.Cursor,
            request.PageSize);

        IAsyncEnumerable<HistoryItem> items = _orderService.SearchOrderHistory(query, context.CancellationToken);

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
                            NewStatus = MapToOrderStateGrpc(payload.CurrentState),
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

    public OrderStateGrpc MapToOrderStateGrpc(OrderState state)
    {
        return state switch
        {
            OrderState.Created => OrderStateGrpc.OrderStateCreated,
            OrderState.Processing => OrderStateGrpc.OrderStateProcessing,
            OrderState.Completed => OrderStateGrpc.OrderStateCompleted,
            OrderState.Canceled => OrderStateGrpc.OrderStateUnspecified,
            OrderState.Unspecified => OrderStateGrpc.OrderStateUnspecified,
            _ => OrderStateGrpc.OrderStateUnspecified,
        };
    }

    public OrderState MapToOrderState(OrderStateGrpc state)
    {
        return state switch
        {
            OrderStateGrpc.OrderStateUnspecified => OrderState.Unspecified,
            OrderStateGrpc.OrderStateCreated => OrderState.Created,
            OrderStateGrpc.OrderStateProcessing => OrderState.Completed,
            OrderStateGrpc.OrderStateCompleted => OrderState.Completed,
            _ => OrderState.Unspecified,
        };
    }

    public OrderHistoryItemKind MapToOrderHistoryItemKind(OrderHistoryItemKindGrpc kind)
    {
        return kind switch
        {
            OrderHistoryItemKindGrpc.OrderHistoryItemKindUnspecified => OrderHistoryItemKind.Unspecified,
            OrderHistoryItemKindGrpc.OrderHistoryItemKindCreated => OrderHistoryItemKind.Created,
            OrderHistoryItemKindGrpc.OrderHistoryItemKindItemAdded => OrderHistoryItemKind.ItemAdded,
            OrderHistoryItemKindGrpc.OrderHistoryItemKindItemRemoved => OrderHistoryItemKind.ItemRemoved,
            OrderHistoryItemKindGrpc.OrderHistoryItemKindStateChanged => OrderHistoryItemKind.StateChanged,
            _ => OrderHistoryItemKind.Unspecified,
        };
    }
}
