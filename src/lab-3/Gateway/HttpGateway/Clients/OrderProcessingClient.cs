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

    public async Task ApproveOrder(ApproveOrderDto dto, CancellationToken cancellationToken)
    {
        await _client.ApproveOrderAsync(
            new ApproveOrderRequest
            {
                OrderId = dto.OrderId,
                IsApproved = dto.IsApproved,
                ApprovedBy = dto.ApprovedBy,
                FailureReason = dto.FailureReason,
            },
            cancellationToken: cancellationToken);
    }

    public async Task StartOrderPacking(StartOrderPackingDto dto, CancellationToken cancellationToken)
    {
        await _client.StartOrderPackingAsync(
            new StartOrderPackingRequest
            {
                OrderId = dto.OrderId,
                PackingBy = dto.PackingBy,
            },
            cancellationToken: cancellationToken);
    }

    public async Task FinishOrderPacking(FinishOrderPackingDto dto, CancellationToken cancellationToken)
    {
        await _client.FinishOrderPackingAsync(
            new FinishOrderPackingRequest
            {
                OrderId = dto.OrderId,
                IsSuccessful = dto.IsSuccessful,
                FailureReason = dto.FailureReason,
            },
            cancellationToken: cancellationToken);
    }

    public async Task StartOrderDelivery(StartOrderDeliveryDto dto, CancellationToken cancellationToken)
    {
        await _client.StartOrderDeliveryAsync(
            new StartOrderDeliveryRequest
            {
                OrderId = dto.OrderId,
                DeliveredBy = dto.DeliveredBy,
            },
            cancellationToken: cancellationToken);
    }

    public async Task FinishOrderDelivery(FinishOrderDeliveryDto dto, CancellationToken cancellationToken)
    {
        await _client.FinishOrderDeliveryAsync(
            new FinishOrderDeliveryRequest
            {
                OrderId = dto.OrderId,
                IsSuccessful = dto.IsSuccessful,
                FailureReason = dto.FailureReason,
            },
            cancellationToken: cancellationToken);
    }
}
