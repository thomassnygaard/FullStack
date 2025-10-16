using FeedbackSystem.Shared.Abstractions.MessageBroker;
using RabbitMQ.Client;

namespace FeedbackSystem.Shared.Infrastructure.MessageBroker.Rabbit;

public class ChannelFactory : IChannelFactory
{
    private readonly IConnection _connection;
    private readonly ChannelAccessor _channelAccessor;

    public ChannelFactory(IConnection connection, ChannelAccessor channelAccessor)
    {
        _connection = connection;
        _channelAccessor = channelAccessor;
    }

    /// <summary>
    /// Creates a new channel in the message broker.
    /// </summary>
    /// <returns>IModel</returns>  
    public IModel Create()
        => _channelAccessor.Channel ?? (_channelAccessor.Channel = _connection.CreateModel());
}