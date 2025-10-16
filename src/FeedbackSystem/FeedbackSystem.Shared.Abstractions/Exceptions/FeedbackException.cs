namespace FeedbackSystem.Shared.Abstractions.Exceptions;

public abstract class FeedbackException : Exception
{
    public string Display { get; }
    protected FeedbackException(string message, string display = "") : base(message)
    {
        Display = display;
    }
}