using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Domain.Events;

internal class EmptyCommentIdException : DomainException
{
    public EmptyCommentIdException() : base("Comment ID cannot be empty.", "Kommentar ID kan ikke være tom.")
    {
    }
}