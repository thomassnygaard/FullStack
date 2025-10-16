using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Domain.Exceptions;

internal class EmptyCommentTextException : DomainException

{
    public EmptyCommentTextException() : base("Comment text cannot be empty.", "Kommentar kan ikke være tom.")
    {
    }
}