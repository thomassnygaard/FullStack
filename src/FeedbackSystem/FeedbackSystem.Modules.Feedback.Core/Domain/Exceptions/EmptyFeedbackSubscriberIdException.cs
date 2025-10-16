using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

internal class EmptyFeedbackSubscriberIdException : DomainException
{
    public EmptyFeedbackSubscriberIdException() : base("Feedback subscriber id cannot be empty.", "Abonnent ID kan ikke være tom.")
    {
    }
}