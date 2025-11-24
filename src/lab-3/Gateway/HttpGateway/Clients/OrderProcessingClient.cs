using HttpGateway.Models.Entities;
using Orders.ProcessingService.Contracts;

namespace HttpGateway.Clients;

public class OrderProcessingClient
{
    private readonly OrderService.OrderServiceClient _client;

    public OrderProcessingClient(OrderService.OrderServiceClient client)
    {
        _client = client;
    }

    public async Task ApproveOrder(ApproveOrderDto approveOrderDto, CancellationToken cancellationToken)
    {
        await _client.ApproveOrderAsync(
            new ApproveOrderRequest
            {
                OrderId = approveOrderDto.OrderId,
                IsApproved = approveOrderDto.IsApproved,
                ApprovedBy = approveOrderDto.ApprovedBy,
                FailureReason = approveOrderDto.FailureReason,
            },
            cancellationToken: cancellationToken);
    }
}
