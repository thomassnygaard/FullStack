using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

internal class EmptyFeedbackIdException : DomainException
{
    public EmptyFeedbackIdException() : base("Feedback ID cannot be empty.","Tilbakemelding ID kan ikke være tom.")
    {
    }
}