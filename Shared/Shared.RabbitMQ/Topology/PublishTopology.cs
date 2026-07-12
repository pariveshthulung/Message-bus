using Shared.RabbitMQ.Enums;

namespace Shared.RabbitMQ.Topology;

public sealed record PublishTopology(
    string Exchange,
    ExchangeKind ExchangeKind = ExchangeKind.Direct,
    string RoutingKey = "",
    bool Durable = true
);
