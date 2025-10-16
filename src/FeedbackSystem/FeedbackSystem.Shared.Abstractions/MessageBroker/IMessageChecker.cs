namespace FeedbackSystem.Shared.Abstractions.MessageBroker;

public interface IMessageChecker
{
    string GetMessageId();
    void SetMessageId(string messageId);
}