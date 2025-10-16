using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Exceptions;

public class InvalidUserException : FeedbackException
{
    public InvalidUserException() : base($"Invalid user", "Ugyldig bruker.")
    {
    }
}