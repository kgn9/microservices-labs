using Confluent.Kafka;
using Lab4.Kafka.Producer;
using Orders.Kafka.Contracts;
using Products.Models.Entities;
using Timestamp = Google.Protobuf.WellKnownTypes.Timestamp;

namespace Products.Presentation.Kafka.Producer;

internal class OrderCreationProducerHandler : IOrderCreationProducerHandler
{
    private readonly IKafkaProducer<OrderCreationKey, OrderCreationValue> _kafkaProducer;

    public OrderCreationProducerHandler(IKafkaProducer<OrderCreationKey, OrderCreationValue> kafkaProducer)
    {
        _kafkaProducer = kafkaProducer;
    }

    public async Task OrderCreated(Order order, CancellationToken cancellationToken)
    {
        var message = new Message<OrderCreationKey, OrderCreationValue>()
        {
            Key = new OrderCreationKey(),
            Value = new OrderCreationValue(),
        };

        message.Key.OrderId = order.Id;
        message.Value.OrderCreated = new OrderCreationValue.Types.OrderCreated
        {
            OrderId = order.Id,
            CreatedAt = Timestamp.FromDateTime(order.CreatedAt),
        };

        await _kafkaProducer.ProduceAsync(message, cancellationToken);
    }

    public async Task OrderProcessingStarted(long orderId, DateTime startedAt, CancellationToken cancellationToken)
    {
        var message = new Message<OrderCreationKey, OrderCreationValue>()
        {
            Key = new OrderCreationKey(),
            Value = new OrderCreationValue(),
        };

        message.Key.OrderId = orderId;
        message.Value.OrderProcessingStarted = new OrderCreationValue.Types.OrderProcessingStarted
        {
            OrderId = orderId,
            StartedAt = Timestamp.FromDateTime(startedAt),
        };

        await _kafkaProducer.ProduceAsync(message, cancellationToken);
    }
}