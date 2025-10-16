using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

internal class EmptyFeedbackTextException : DomainException
{
    public EmptyFeedbackTextException() : base("Feedback text cannot be empty.", "Tilbakemeldings tekst kan ikke være tom.")
    {
    }
}