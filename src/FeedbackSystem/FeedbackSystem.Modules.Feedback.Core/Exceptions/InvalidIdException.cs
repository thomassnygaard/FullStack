using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Exceptions;

public class InvalidIdException : FeedbackException
{
    public InvalidIdException() : base("Given ID could not be parsed to GUID.", "Gitt ID er ikke av type GUID.")
    {
    }
}