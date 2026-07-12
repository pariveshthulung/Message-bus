using RabbitMQ.Client;

namespace Shared.RabbitMQ.Abstractions;

public interface IChannelFactory
{
    ValueTask<IChannel> CreateAsync(CancellationToken cancellationToken = default);
}
