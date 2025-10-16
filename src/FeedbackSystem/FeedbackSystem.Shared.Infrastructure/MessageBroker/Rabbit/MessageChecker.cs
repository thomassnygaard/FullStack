using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Shared.Infrastructure.MessageBroker.Rabbit;

public class MessageChecker : IMessageChecker
{
    private readonly AsyncLocal<string> _value = new();

    /// <summary>
    /// Used to get the identifier for a message.
    /// </summary>
    /// <returns>string</returns>  
    public string GetMessageId()
        => _value.Value;


    /// <summary>
    /// Sets the id for a message.
    /// </summary>
    public void SetMessageId(string messageId)
        => _value.Value = messageId;
}