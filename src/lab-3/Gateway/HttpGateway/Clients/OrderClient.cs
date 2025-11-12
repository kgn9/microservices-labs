using Grpc.Clients.Order;
using Grpc.Core;
using Grpc.Net.Client;
using HttpGateway.Models.Entities;
using HttpGateway.Models.HistoryItems;

namespace HttpGateway.Clients;

public class OrderClient
{
    private readonly OrderService.OrderServiceClient _client;
    private readonly ILogger<OrderClient> _logger;

    public OrderClient(OrderService.OrderServiceClient client, ILogger<OrderClient> logger)
    {
        var channel = GrpcChannel.ForAddress("http://localhost:8081");

        _client = new OrderService.OrderServiceClient(channel);

        _logger = logger;
    }

    public async Task<OrderDto> CreateOrderAsync(OrderDto orderDto)
    {
        CreateOrderResponse response = await _client.CreateOrderAsync(new CreateOrderRequest
        {
            CreatedBy = orderDto.CreateBy,
        });

        return new OrderDto(
            response.Id,
            response.State,
            response.CreatedBy,
            response.CreatedAt.ToDateTime());
    }

    public async Task AddItemAsync(long orderId, long productId)
    {
        AddProductToOrderResponse response = await _client.AddProductToOrderAsync(
            new AddProductToOrderRequest
            {
                OrderId = orderId,
                ProductId = productId,
            });
    }

    public async Task RemoveItemAsync(long orderId, long productId)
    {
        RemoveProductFromOrderResponse response = await _client.RemoveProductFromOrderAsync(
            new RemoveProductFromOrderRequest
            {
                OrderId = orderId,
                ProductId = productId,
            });
    }

    public async Task UpdateOrderStateAsync(long orderId, string newState)
    {
        switch (newState)
        {
            case "Processing":
                await _client.StartProcessingOrderAsync(new StartProcessingOrderRequest
                {
                    OrderId = orderId,
                });
                break;

            case "Completed":
                await _client.CompleteOrderAsync(new CompleteOrderRequest
                {
                    OrderId = orderId,
                });
                break;

            default:
                break;
        }
    }

    public async IAsyncEnumerable<OrderDto> QueryOrdersAsync(int pageSize)
    {
        using AsyncServerStreamingCall<QueryOrdersResponse> stream = _client.QueryOrders(
            new QueryOrdersRequest
            {
                PageSize = pageSize,
            });

        await foreach (QueryOrdersResponse? response in stream.ResponseStream.ReadAllAsync())
        {
            yield return new OrderDto(
                response.OrderId,
                response.State,
                response.CreatedBy,
                response.CreatedAt.ToDateTime());
        }
    }

    public async IAsyncEnumerable<HistoryItemDto> QueryOrderHistoryAsync(long orderId, int pageSize)
    {
        using AsyncServerStreamingCall<SearchHistoryResponse> stream = _client.SearchHistory(
            new SearchHistoryRequest
            {
                OrderId = orderId,
                PageSize = pageSize,
            });

        await foreach (SearchHistoryResponse? response in stream.ResponseStream.ReadAllAsync())
        {
            var dto = new HistoryItemDto
            {
                Id = response.Id,
                OrderId = response.OrderId,
                CreatedAt = response.CreatedAt.ToDateTime(),
            };

            switch (response.RecordDetailCase)
            {
                case SearchHistoryResponse.RecordDetailOneofCase.Created:
                    dto.Item = new HistoryOrderCreated(response.Created.CreatedBy);
                    break;

                case SearchHistoryResponse.RecordDetailOneofCase.StatusChanged:
                    dto.Item = new HistoryStateChanged(response.StatusChanged.NewStatus);
                    break;

                case SearchHistoryResponse.RecordDetailOneofCase.ItemChanged:
                    OrderItemChangedHistory itemChanged = response.ItemChanged;
                    dto.Item = new HistoryItemChanged(itemChanged.ProductId, itemChanged.QuantityDelta);
                    break;

                default:
                    break;
            }

            yield return dto;
        }
    }

    public string TestMessage(string message)
    {
        _logger.LogInformation($"Recieved Message: {message}");

        TestMessageResponse response = _client.TestMessage(new TestMessageRequest
        {
            Message = "Client: " + message,
        });

        _logger.LogInformation($"Recieved Response: {response.Message}");

        return response.Message;
    }
}
