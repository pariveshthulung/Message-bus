using Shared.RabbitMQ.Enums;

namespace Shared.RabbitMQ.Topology;

public sealed record ConsumeTopology(
    string Exchange,
    string Queue,
    ExchangeKind ExchangeKind = ExchangeKind.Direct,
    string RoutingKey = "",
    bool Durable = true,
    bool Exclusive = false,
    bool AutoDelete = false
);
