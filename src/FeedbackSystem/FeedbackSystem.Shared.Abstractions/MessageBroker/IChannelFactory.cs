using RabbitMQ.Client;

namespace FeedbackSystem.Shared.Abstractions.MessageBroker;

public interface IChannelFactory
{
    IModel Create();
}