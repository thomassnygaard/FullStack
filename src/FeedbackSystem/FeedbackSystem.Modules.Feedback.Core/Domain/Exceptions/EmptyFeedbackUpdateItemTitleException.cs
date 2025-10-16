using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

public class EmptyFeedbackUpdateItemTitleException : DomainException
{
    public EmptyFeedbackUpdateItemTitleException() : base("Feedback update item title cannot be empty", "Tittel på hendelselogg kan ikke være tom.")
    {
    }
}