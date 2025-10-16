using RabbitMQ.Client.Events;

namespace FeedbackSystem.Shared.Abstractions.MessageBroker;

public interface IMessageSubscriber
{
    IMessageSubscriber Subscribe<T>(string queue, string routingKey, string exchange,
        Func<T, BasicDeliverEventArgs, Task> handle) where T : class, IMessage;
}