using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using Shared.RabbitMQ.Abstractions;
using Shared.RabbitMQ.Configuration;

namespace Shared.RabbitMQ.Connection;

public sealed class RabbitMqConnection : IRabbitMqConnection
{
    private readonly RabbitMqSettings _settings;

    private readonly SemaphoreSlim _lock = new(1, 1);

    private IConnection? _connection;

    public RabbitMqConnection(IOptions<RabbitMqSettings> options)
    {
        _settings = options.Value;
    }

    public async ValueTask<IChannel> CreateChannelAsync(
        CancellationToken cancellationToken = default
    )
    {
        if (_connection is null || !_connection.IsOpen)
        {
            await _lock.WaitAsync(cancellationToken);

            try
            {
                if (_connection is null || !_connection.IsOpen)
                {
                    var factory = new ConnectionFactory
                    {
                        HostName = _settings.HostName,
                        Port = _settings.Port,
                        UserName = _settings.UserName,
                        Password = _settings.Password,
                        VirtualHost = _settings.VirtualHost
                    };

                    _connection = await factory.CreateConnectionAsync(cancellationToken);
                }
            }
            finally
            {
                _lock.Release();
            }
        }

        return await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }

        _lock.Dispose();
    }
}
