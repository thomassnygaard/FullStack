using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

internal class EmptyFeedbackTitleException : DomainException
{
    public EmptyFeedbackTitleException() : base("Feedback title cannot be empty.","Tilbakemeldings tittel kan ikke være tom.")
    {
    }
}