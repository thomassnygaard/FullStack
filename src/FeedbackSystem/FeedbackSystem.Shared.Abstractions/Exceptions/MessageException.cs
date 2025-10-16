namespace FeedbackSystem.Shared.Abstractions.Exceptions;

public class MessageException : Exception
{
    protected MessageException(string message) : base(message)
    {
    }
}