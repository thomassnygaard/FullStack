using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

internal class EmptyFeedbackUserIdException : DomainException
{
    public EmptyFeedbackUserIdException() : base("Feedback user ID cannot be empty.","Tilbakemeldings bruker ID kan ikke være tom.")
    {
    }
}