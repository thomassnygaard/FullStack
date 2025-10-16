using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

internal class EmptyStatusTypeException : DomainException
{
    public EmptyStatusTypeException() : base("Status type cannot be empty.","Status type kan ikke være tom.")
    {
    }
}