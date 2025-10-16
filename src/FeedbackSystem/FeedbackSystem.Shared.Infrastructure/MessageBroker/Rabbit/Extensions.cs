using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace FeedbackSystem.Shared.Infrastructure.MessageBroker.Rabbit;

public static class Extensions
{
    /// <summary>
    /// Adds RabbitMQ message broker to the project.
    /// </summary>
    public static IServiceCollection AddRabbit(this IServiceCollection services)
    {
        // Gets the rabbit options from appsettings.json in API folder.
        var options = services.GetOptions<RabbitOptions>("rabbit");
        services.AddSingleton(options);
        
        // From RabbitMQ.Client for creating connection based on our options.
        var factory = new ConnectionFactory();
        var connection = factory.CreateConnection();
        services.AddSingleton(connection);
        
        services.AddSingleton<ChannelAccessor>();
        services.AddSingleton<IChannelFactory, ChannelFactory>();
        services.AddSingleton<IMessagePublisher, MessagePublisher>();
        services.AddSingleton<IMessageSubscriber, MessageSubscriber>();
        services.AddSingleton<IMessageChecker, MessageChecker>();

        return services;
    }
}