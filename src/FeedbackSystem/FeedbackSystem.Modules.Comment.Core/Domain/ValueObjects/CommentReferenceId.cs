using FeedbackSystem.Modules.Comment.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Domain.ValueObjects;

public class CommentReferenceId
{
    public Guid Value { get; private set; }
    
    public CommentReferenceId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new EmptyCommentReferenceIdException();
        }
        Value = value;
    }
    
    public static implicit operator Guid(CommentReferenceId id)
        => id.Value;

    public static implicit operator CommentReferenceId(Guid id)
        => new(id);
}