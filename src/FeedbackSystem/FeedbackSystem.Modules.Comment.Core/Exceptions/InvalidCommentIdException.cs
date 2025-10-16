using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Exceptions;

internal class InvalidCommentIdException : CommentException
{
    public InvalidCommentIdException() : base("Comment ID is invalid", "Ugyldig kommentar ID.")
    {
    }
}