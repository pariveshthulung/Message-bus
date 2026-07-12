using RabbitMQ.Client;
using Shared.RabbitMQ.Abstractions;
using Shared.RabbitMQ.Topology;

namespace Shared.RabbitMQ.Publisher;

public sealed class RabbitMqPublisher : IRabbitMqPublisher
{
    private readonly IChannelFactory _channelFactory;
    private readonly IMessageSerializer _serializer;
    private readonly IRabbitMqTopologyManager _topologyManager;

    public RabbitMqPublisher(
        IChannelFactory channelFactory,
        IMessageSerializer serializer,
        IRabbitMqTopologyManager topologyManager
    )
    {
        _channelFactory = channelFactory;
        _serializer = serializer;
        _topologyManager = topologyManager;
    }

    public async Task PublishAsync<T>(
        T message,
        PublishTopology topology,
        CancellationToken cancellationToken = default
    )
    {
        await using var channel = await _channelFactory.CreateAsync(cancellationToken);

        await _topologyManager.EnsurePublishTopologyAsync(channel, topology, cancellationToken);

        var body = _serializer.Serialize(message);

        await channel.BasicPublishAsync(
            exchange: topology.Exchange,
            routingKey: topology.RoutingKey,
            mandatory: false,
            body: body,
            cancellationToken: cancellationToken
        );
    }
}
