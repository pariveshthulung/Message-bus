using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.RabbitMQ.Abstractions;
using Shared.RabbitMQ.Configuration;
using Shared.RabbitMQ.Connection;
using Shared.RabbitMQ.Publisher;
using Shared.RabbitMQ.Serialization;
using Shared.RabbitMQ.Topology;

namespace Shared.RabbitMQ.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRabbitMq(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<RabbitMqSettings>(
            configuration.GetSection(RabbitMqSettings.SectionName)
        );

        services.AddSingleton<IMessageSerializer, JsonMessageSerializer>();

        services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
        services.AddSingleton<IChannelFactory, RabbitMqChannelFactory>();
        services.AddSingleton<IRabbitMqTopologyManager, RabbitMqTopologyManager>();
        services.AddSingleton<IRabbitMqPublisher, RabbitMqPublisher>();
        return services;
    }
}
