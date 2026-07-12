using RabbitMQ.Client;
using Shared.RabbitMQ.Abstractions;

namespace Shared.RabbitMQ.Connection;

public sealed class RabbitMqChannelFactory : IChannelFactory
{
    private readonly IRabbitMqConnection _connection;

    public RabbitMqChannelFactory(IRabbitMqConnection connection)
    {
        _connection = connection;
    }

    public ValueTask<IChannel> CreateAsync(CancellationToken cancellationToken = default)
    {
        return _connection.CreateChannelAsync(cancellationToken);
    }
}
