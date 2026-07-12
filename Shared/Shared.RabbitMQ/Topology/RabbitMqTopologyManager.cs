using RabbitMQ.Client;

namespace Shared.RabbitMQ.Topology;

public sealed class RabbitMqTopologyManager : IRabbitMqTopologyManager
{
    public async Task EnsurePublishTopologyAsync(
        IChannel channel,
        PublishTopology topology,
        CancellationToken cancellationToken = default
    )
    {
        await channel.ExchangeDeclareAsync(
            exchange: topology.Exchange,
            type: topology.ExchangeKind.ToString(),
            durable: topology.Durable,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken
        );
    }

    public async Task EnsureConsumeTopologyAsync(
        IChannel channel,
        ConsumeTopology topology,
        CancellationToken cancellationToken = default
    )
    {
        await channel.ExchangeDeclareAsync(
            exchange: topology.Exchange,
            type: topology.ExchangeKind.ToString(),
            durable: topology.Durable,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken
        );

        await channel.QueueDeclareAsync(
            queue: topology.Queue,
            durable: topology.Durable,
            exclusive: topology.Exclusive,
            autoDelete: topology.AutoDelete,
            arguments: null,
            cancellationToken: cancellationToken
        );

        await channel.QueueBindAsync(
            queue: topology.Queue,
            exchange: topology.Exchange,
            routingKey: topology.RoutingKey,
            arguments: null,
            cancellationToken: cancellationToken
        );
    }
}
