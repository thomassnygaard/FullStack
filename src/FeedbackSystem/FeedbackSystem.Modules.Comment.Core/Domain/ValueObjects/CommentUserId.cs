using FeedbackSystem.Modules.Comment.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Domain.ValueObjects;

public class CommentUserId
{
    public Guid Value { get; private set; }
    
    public CommentUserId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new EmptyCommentUserIdException();
        }
        Value = value;
    }
    
    public static implicit operator Guid(CommentUserId id)
        => id.Value;

    public static implicit operator CommentUserId(Guid id)
        => new(id);
}