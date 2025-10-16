namespace FeedbackSystem.Shared.Abstractions.MessageBroker;

public interface IMessagePublisher
{
    Task Publish<T>(string exchange, string routingKey, T message, string? messageId = default)
        where T : class, IMessage;
}