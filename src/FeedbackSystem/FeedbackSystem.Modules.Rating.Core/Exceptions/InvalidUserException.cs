using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Rating.Core.Exceptions;

public class InvalidUserException : CustomException
{
    public InvalidUserException() : base($"Invalid user", "Ugyldig bruker.")
    {
    }
}