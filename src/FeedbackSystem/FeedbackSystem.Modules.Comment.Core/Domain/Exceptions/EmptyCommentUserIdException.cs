using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Domain.Exceptions;

internal class EmptyCommentUserIdException : DomainException
{
    public EmptyCommentUserIdException() : base("Comment author user ID cannot be empty", "Kommentaren må ha et bruker ID")
    {
    }
}