namespace FeedbackSystem.Shared.Abstractions.Exceptions;

public abstract class DomainException : Exception
{
    public string Display { get; }
    protected DomainException(string message, string display = "") : base(message)
    {
        Display = display;
    }
}