using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Exceptions;

internal class InvalidCommentReferenceIdException : CommentException
{
    public InvalidCommentReferenceIdException() : base("Comment reference ID is invalid", "Ugyldig kommentar referanse ID.")
    {
    }
}