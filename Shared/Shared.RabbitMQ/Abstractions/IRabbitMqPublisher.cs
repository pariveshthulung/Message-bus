using Shared.RabbitMQ.Topology;

namespace Shared.RabbitMQ.Abstractions;

public interface IRabbitMqPublisher
{
    Task PublishAsync<T>(
        T message,
        PublishTopology topology,
        CancellationToken cancellationToken = default
    );
}
