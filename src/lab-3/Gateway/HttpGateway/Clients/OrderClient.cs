using Grpc.Clients.Order;
using Grpc.Core;
using HttpGateway.Models.Entities;
using HttpGateway.Models.Enums;
using HttpGateway.Models.HistoryItems;
using HttpGateway.Models.Queries;
using System.Runtime.CompilerServices;

namespace HttpGateway.Clients;

public class OrderClient
{
    private readonly OrderCreationService.OrderCreationServiceClient _client;

    public OrderClient(OrderCreationService.OrderCreationServiceClient client)
    {
        _client = client;
    }

    public async Task<OrderDto> CreateOrderAsync(OrderRequest orderRequest, CancellationToken cancellationToken)
    {
        CreateOrderResponse response = await _client.CreateOrderAsync(
            new CreateOrderRequest
            {
                CreatedBy = orderRequest.CreateBy,
            },
            cancellationToken: cancellationToken);

        return new OrderDto(
            response.Id,
            MapToOrderState(response.State),
            response.CreatedBy,
            response.CreatedAt.ToDateTime());
    }

    public async Task AddItemAsync(long orderId, long productId, int quantity, CancellationToken cancellationToken)
    {
        await _client.AddProductToOrderAsync(
            new AddProductToOrderRequest
            {
                OrderId = orderId,
                ProductId = productId,
                Quantity = quantity,
            },
            cancellationToken: cancellationToken);
    }

    public async Task RemoveItemAsync(long orderId, long productId, CancellationToken cancellationToken)
    {
        RemoveProductFromOrderResponse response = await _client.RemoveProductFromOrderAsync(
            new RemoveProductFromOrderRequest
            {
                OrderId = orderId,
                ProductId = productId,
            },
            cancellationToken: cancellationToken);
    }

    public async Task UpdateOrderStateAsync(long orderId, OrderState newState, CancellationToken cancellationToken)
    {
        switch (newState)
        {
            case OrderState.Processing:
                await _client.StartProcessingOrderAsync(
                    new StartProcessingOrderRequest
                    {
                        OrderId = orderId,
                    },
                    cancellationToken: cancellationToken);
                break;

            case OrderState.Completed:
                await _client.CompleteOrderAsync(
                    new CompleteOrderRequest
                    {
                        OrderId = orderId,
                    },
                    cancellationToken: cancellationToken);
                break;

            case OrderState.Canceled:
                await _client.CancelOrderAsync(
                    new CancelOrderRequest
                    {
                        OrderId = orderId,
                    },
                    cancellationToken: cancellationToken);
                break;

            default:
                break;
        }
    }

    public async IAsyncEnumerable<OrderDto> QueryOrdersAsync(OrderQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using AsyncServerStreamingCall<QueryOrdersResponse> stream = _client.QueryOrders(
            new QueryOrdersRequest
            {
                PageSize = query.PageSize,
                Cursor = query.Cursor,
                CreatedBy = query.CreatedBy is null ? string.Empty : query.CreatedBy,
                State = MapToOrderStateGrpc(query.State is null ? OrderState.Unspecified : query.State.Value),
                Ids = { query.Ids ?? Array.Empty<long>() },
            });

        await foreach (QueryOrdersResponse? response in stream.ResponseStream.ReadAllAsync(cancellationToken: cancellationToken))
        {
            yield return new OrderDto(
                response.OrderId,
                MapToOrderState(response.State),
                response.CreatedBy,
                response.CreatedAt.ToDateTime());
        }
    }

    public async IAsyncEnumerable<HistoryItem> QueryOrderHistoryAsync(
        long orderId,
        HistoryItemQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using AsyncServerStreamingCall<SearchHistoryResponse> stream = _client.SearchHistory(
            new SearchHistoryRequest
            {
                OrderId = orderId,
                PageSize = query.PageSize,
                Cursor = query.Cursor,
                Kind = MapToOrderHistoryItemKindGrpc(query.Kind is null ? OrderHistoryItemKind.Unspecified : query.Kind.Value),
                Ids = { query.Ids ?? Array.Empty<long>() },
            },
            cancellationToken: cancellationToken);

        await foreach (SearchHistoryResponse? response in stream.ResponseStream.ReadAllAsync(cancellationToken: cancellationToken))
        {
            HistoryItem dto = new();

            switch (response.RecordDetailCase)
            {
                case SearchHistoryResponse.RecordDetailOneofCase.Created:
                    dto = new HistoryOrderCreated(response.Created.CreatedBy);
                    break;

                case SearchHistoryResponse.RecordDetailOneofCase.StatusChanged:
                    dto = new HistoryStateChanged(MapToOrderState(response.StatusChanged.NewStatus));
                    break;

                case SearchHistoryResponse.RecordDetailOneofCase.ItemChanged:
                    OrderItemChangedHistory itemChanged = response.ItemChanged;
                    dto = new HistoryItemChanged(itemChanged.ProductId, itemChanged.QuantityDelta);
                    break;

                default:
                    break;
            }

            dto.Id = response.Id;
            dto.OrderId = response.OrderId;
            dto.CreatedAt = response.CreatedAt.ToDateTime();

            yield return dto;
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

    public OrderHistoryItemKindGrpc MapToOrderHistoryItemKindGrpc(OrderHistoryItemKind kind)
    {
        return kind switch
        {
            OrderHistoryItemKind.Unspecified => OrderHistoryItemKindGrpc.OrderHistoryItemKindUnspecified,
            OrderHistoryItemKind.Created => OrderHistoryItemKindGrpc.OrderHistoryItemKindCreated,
            OrderHistoryItemKind.ItemAdded => OrderHistoryItemKindGrpc.OrderHistoryItemKindStateChanged,
            OrderHistoryItemKind.ItemRemoved => OrderHistoryItemKindGrpc.OrderHistoryItemKindStateChanged,
            OrderHistoryItemKind.StateChanged => OrderHistoryItemKindGrpc.OrderHistoryItemKindStateChanged,
            _ => OrderHistoryItemKindGrpc.OrderHistoryItemKindUnspecified,
        };
    }
}
