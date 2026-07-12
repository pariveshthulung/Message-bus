namespace Shared.RabbitMQ.Topology.Models;

public sealed record QueueDefinition(
    string Name,
    bool Durable = true,
    bool Exclusive = false,
    bool AutoDelete = false
);
