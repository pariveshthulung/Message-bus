using RabbitMQ.Client;
using Shared.RabbitMQ.Topology.Models;

namespace Shared.RabbitMQ.Topology;

public interface IRabbitMqTopologyManager
{
    Task EnsurePublishTopologyAsync(
        IChannel channel,
        PublishTopology topology,
        CancellationToken cancellationToken = default
    );

    Task EnsureConsumeTopologyAsync(
        IChannel channel,
        ConsumeTopology topology,
        CancellationToken cancellationToken = default
    );
}
