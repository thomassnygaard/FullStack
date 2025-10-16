using FeedbackSystem.Modules.Comment.Core.Domain.Events;

namespace FeedbackSystem.Modules.Comment.Core.Domain.ValueObjects;

public class CommentId
{
    public Guid Value { get; private set; }
    
    public CommentId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new EmptyCommentIdException();
        }
        Value = value;
    }
    
    public static implicit operator Guid(CommentId id)
        => id.Value;

    public static implicit operator CommentId(Guid id)
        => new(id);
}