using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Exceptions;

internal class InvalidUserIdException : CommentException
{
    public InvalidUserIdException() : base("User ID is invalid or empty.", "Bruker ID er ikke gyldig eller tomt.")
    {
    }
}