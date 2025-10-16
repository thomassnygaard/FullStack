using System.Text;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
using Newtonsoft.Json;
using RabbitMQ.Client;

namespace FeedbackSystem.Shared.Infrastructure.MessageBroker.Rabbit;

public class MessagePublisher : IMessagePublisher
{
    private readonly IModel _channel;
    public MessagePublisher(IChannelFactory channelFactory)
    {
        _channel = channelFactory.Create();
    }

    /// <summary>
    /// Used to publish events for other modules to use in the application.
    /// </summary>
    public async Task Publish<T>(string exchange, string messageName, T message, string? messageId = default) where T : class, IMessage
    {
        // First the message needs to be serialized.
        var serialized = JsonConvert.SerializeObject(message);
        var body = Encoding.UTF8.GetBytes(serialized);

        var properties = _channel.CreateBasicProperties();
        
        properties.MessageId = messageId ?? Guid.NewGuid().ToString("N");

        // Declares a exchange and publishes the message.
        _channel.ExchangeDeclare(exchange, "topic", false, false);
        
        // Publishes a message to the declared Exchange. For example a FeedbackCreated message is sent to the Feedbacks exchange.
        _channel.BasicPublish(exchange, messageName, mandatory:true, properties,body);
        await Task.CompletedTask;
    }
}