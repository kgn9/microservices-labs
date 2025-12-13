using Products.Models.Entities;

namespace Products.Presentation.Kafka.Producer;

public interface IOrderCreationProducerHandler
{
    Task OrderCreated(Order order, CancellationToken cancellationToken);

    Task OrderProcessingStarted(long orderId, DateTime startedAt, CancellationToken cancellationToken);
}