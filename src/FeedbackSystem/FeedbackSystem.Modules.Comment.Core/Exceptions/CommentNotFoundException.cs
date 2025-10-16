using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Exceptions;

public class CommentNotFoundException : CommentException
{
    public CommentNotFoundException(Guid id) : base($"Could not find comment with ID: {id}", "Kunne ikke få tak i kommentar.")
    {
    }
}