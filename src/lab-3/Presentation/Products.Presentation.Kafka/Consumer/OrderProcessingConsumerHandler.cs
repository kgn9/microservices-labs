using Confluent.Kafka;
using Lab4.Kafka.Consumer;
using Orders.Kafka.Contracts;
using Products.Contracts;
using Products.Models.Enums;
using Products.Models.Payloads;

namespace Products.Presentation.Kafka.Consumer;

internal class OrderProcessingConsumerHandler : IKafkaConsumerHandler<OrderProcessingKey, OrderProcessingValue>
{
    private readonly IOrderService _orderService;

    public OrderProcessingConsumerHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task HandleAsync(
        IEnumerable<Message<OrderProcessingKey, OrderProcessingValue>> messages,
        CancellationToken cancellationToken)
    {
        foreach (Message<OrderProcessingKey, OrderProcessingValue> message in messages)
        {
            switch (message.Value.EventCase)
            {
                case OrderProcessingValue.EventOneofCase.ApprovalReceived:
                    if (!message.Value.ApprovalReceived.IsApproved)
                        await _orderService.CancelOrder(message.Value.ApprovalReceived.OrderId, cancellationToken);

                    await _orderService.AddHistoryRecord(
                        message.Value.ApprovalReceived.OrderId,
                        OrderHistoryItemKind.StateChanged,
                        new HistoryProcessingStateChangedPayload("Approved"),
                        cancellationToken);

                    break;

                case OrderProcessingValue.EventOneofCase.PackingStarted:
                    await _orderService.AddHistoryRecord(
                        message.Value.ApprovalReceived.OrderId,
                        OrderHistoryItemKind.StateChanged,
                        new HistoryProcessingStateChangedPayload("Packing started"),
                        cancellationToken);

                    break;

                case OrderProcessingValue.EventOneofCase.PackingFinished:
                    if (!message.Value.PackingFinished.IsFinishedSuccessfully)
                        await _orderService.CancelOrder(message.Value.PackingFinished.OrderId, cancellationToken);

                    await _orderService.AddHistoryRecord(
                        message.Value.ApprovalReceived.OrderId,
                        OrderHistoryItemKind.StateChanged,
                        new HistoryProcessingStateChangedPayload("Packing finished"),
                        cancellationToken);

                    break;

                case OrderProcessingValue.EventOneofCase.DeliveryStarted:
                    await _orderService.AddHistoryRecord(
                        message.Value.ApprovalReceived.OrderId,
                        OrderHistoryItemKind.StateChanged,
                        new HistoryProcessingStateChangedPayload("Delivery started"),
                        cancellationToken);

                    break;

                case OrderProcessingValue.EventOneofCase.DeliveryFinished:
                    if (!message.Value.DeliveryFinished.IsFinishedSuccessfully)
                        await _orderService.CancelOrder(message.Value.DeliveryFinished.OrderId, cancellationToken);

                    await _orderService.CompleteOrder(message.Value.DeliveryFinished.OrderId, cancellationToken);
                    await _orderService.AddHistoryRecord(
                        message.Value.ApprovalReceived.OrderId,
                        OrderHistoryItemKind.StateChanged,
                        new HistoryProcessingStateChangedPayload("Delivery finished"),
                        cancellationToken);

                    break;

                case OrderProcessingValue.EventOneofCase.None:
                    break;

                default:
                    break;
            }
        }
    }
}