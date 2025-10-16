using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Exceptions;

internal class InvalidUserException : CommentException
{
    public InvalidUserException() : base("User is null or empty.", "Fant ingen bruker.")
    {
    }
}