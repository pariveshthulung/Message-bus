using RabbitMQ.Client;
using Shared.RabbitMQ.Topology.Models;

namespace Shared.RabbitMQ.Topology;

public static class RabbitMqTopology
{
    public static readonly TopologyDefinition ProductOrderCreated =
        new()
        {
            Exchange = new ExchangeDefinition("order.created", ExchangeType.Fanout),

            Queue = new QueueDefinition("product.queue"),

            Binding = new BindingDefinition("product.queue", "order.created")
        };

    public static readonly TopologyDefinition AnalyticsOrderCreated =
        new()
        {
            Exchange = new ExchangeDefinition("order.created", ExchangeType.Fanout),

            Queue = new QueueDefinition("analytics.queue"),

            Binding = new BindingDefinition("analytics.queue", "order.created")
        };

    public static readonly TopologyDefinition PaymentProductReserved =
        new()
        {
            Exchange = new ExchangeDefinition("product.reserved", ExchangeType.Fanout),

            Queue = new QueueDefinition("payment.queue"),

            Binding = new BindingDefinition("payment.queue", "product.reserved")
        };
}
