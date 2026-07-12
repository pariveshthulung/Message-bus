using RabbitMQ.Client;

namespace Shared.RabbitMQ.Abstractions;

public interface IRabbitMqConnection : IAsyncDisposable
{
    ValueTask<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default);
}
