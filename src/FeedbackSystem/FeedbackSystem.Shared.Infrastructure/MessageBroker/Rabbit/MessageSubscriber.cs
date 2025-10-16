using System.Text;
using System.Text.Json.Nodes;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FeedbackSystem.Shared.Infrastructure.MessageBroker.Rabbit;

public class MessageSubscriber : IMessageSubscriber
{

    private readonly IMessageChecker _messageAccessor;
    private readonly IModel _channel;

    public MessageSubscriber(IMessageChecker messageAccessor, IChannelFactory channelFactory)
    {
        _messageAccessor = messageAccessor;
        _channel = channelFactory.Create();
    }

    /// <summary>
    /// Used to subscribe to events that happen from other modules in the system.
    /// The type of message that is subscribed to is T
    /// </summary>
    public IMessageSubscriber Subscribe<T>(string queue, string messageName, string exchange, Func<T, BasicDeliverEventArgs, Task> handle) where T : class, IMessage
    {
        // Declared a exchange under topic
        _channel.ExchangeDeclare(exchange,"topic",durable:false,autoDelete:false,null);
        
        // Queue is created
        _channel.QueueDeclare(queue, durable: false, autoDelete: false, exclusive: false);
        
        // Queue is binded with the exchange that is chosen. Like Feedbacks. Routingkey kan be 
        _channel.QueueBind(queue,exchange,messageName);
        
        _channel.BasicQos(0,1,false);

        var consumer = new EventingBasicConsumer(_channel);
        
        // For handling received messages
        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var messsage = JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(body));
            _messageAccessor.SetMessageId(ea.BasicProperties.MessageId);

            await handle(messsage, ea);

            _channel.BasicAck(ea.DeliveryTag, multiple: false);
        };

        // Subscribes 
        _channel.BasicConsume(queue, autoAck: false, consumer: consumer);

        return this;
    }
}