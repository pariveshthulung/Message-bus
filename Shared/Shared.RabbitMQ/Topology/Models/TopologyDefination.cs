namespace Shared.RabbitMQ.Topology.Models;

public sealed class TopologyDefinition
{
    public required ExchangeDefinition Exchange { get; init; }
    public required QueueDefinition Queue { get; init; }
    public required BindingDefinition Binding { get; init; }
}
