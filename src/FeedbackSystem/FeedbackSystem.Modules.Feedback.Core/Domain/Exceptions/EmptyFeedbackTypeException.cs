using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

internal class EmptyFeedbackTypeException : DomainException
{
    public EmptyFeedbackTypeException() : base("Feedback type cannot be empty.","Tilbakemeldings type kan ikke være tom.")
    {
    }
}