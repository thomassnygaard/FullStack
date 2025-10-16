namespace FeedbackSystem.Shared.Abstractions.Exceptions;

public class CommentException : Exception
{
    public string Display { get; }
    protected CommentException(string message, string display = "") : base(message)
    {
        Display = display;
    }
}