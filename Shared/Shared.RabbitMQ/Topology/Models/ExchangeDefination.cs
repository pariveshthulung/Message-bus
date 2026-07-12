using RabbitMQ.Client;

namespace Shared.RabbitMQ.Topology.Models;

public sealed record ExchangeDefinition(
    string Name,
    string Type = ExchangeType.Fanout,
    bool Durable = true,
    bool AutoDelete = false
);
