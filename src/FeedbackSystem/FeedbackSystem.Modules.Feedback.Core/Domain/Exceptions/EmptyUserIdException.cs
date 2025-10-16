using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

internal class EmptyUserIdException : DomainException
{
    public EmptyUserIdException() : base("User ID cannot be empty.","Bruker ID kan ikke være tom.")
    {
    }
}