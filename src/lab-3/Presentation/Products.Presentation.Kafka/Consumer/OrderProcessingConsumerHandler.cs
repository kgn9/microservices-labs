using Confluent.Kafka;
using Lab4.Kafka.Consumer;
using Orders.Kafka.Contracts;
using Products.Contracts;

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
                    break;

                case OrderProcessingValue.EventOneofCase.PackingStarted:
                    break;

                case OrderProcessingValue.EventOneofCase.PackingFinished:
                    if (!message.Value.PackingFinished.IsFinishedSuccessfully)
                        await _orderService.CancelOrder(message.Value.PackingFinished.OrderId, cancellationToken);
                    break;

                case OrderProcessingValue.EventOneofCase.DeliveryStarted:
                    break;

                case OrderProcessingValue.EventOneofCase.DeliveryFinished:
                    if (!message.Value.DeliveryFinished.IsFinishedSuccessfully)
                        await _orderService.CancelOrder(message.Value.DeliveryFinished.OrderId, cancellationToken);
                    else
                        await _orderService.CompleteOrder(message.Value.DeliveryFinished.OrderId, cancellationToken);
                    break;

                case OrderProcessingValue.EventOneofCase.None:
                    break;

                default:
                    break;
            }
        }
    }
}