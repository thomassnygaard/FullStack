using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Infrastructure.MessageBroker.Rabbit;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Shared.Infrastructure.MessageBroker;

public static class Extensions
{
    /// <summary>
    /// Adds all message brokers in the project.
    /// </summary>
    public static IServiceCollection AddMessageBrokers(this IServiceCollection services)
    {
        // Adds the rabbit message broker
        services.AddRabbit();
     
        return services;
    }
}