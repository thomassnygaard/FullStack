using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Domain.Exceptions;

public class EmptyCommentReferenceIdException : DomainException
{
    public EmptyCommentReferenceIdException() : base("Comment reference ID cannot be empty.", "Kommentaren må referere til et objekt ID")
    {
    }
}