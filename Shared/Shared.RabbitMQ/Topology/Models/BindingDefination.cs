namespace Shared.RabbitMQ.Topology.Models;

public sealed record BindingDefinition(string Queue, string Exchange, string RoutingKey = "");
