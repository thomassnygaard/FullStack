using FeedbackSystem.Modules.Comment.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Comment.Core.Domain.ValueObjects;

public class CommentText
{
    public string Value { get; private set; }
    
    public CommentText(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new EmptyCommentTextException();
        }
        Value = value;
    }
    
    public static implicit operator string(CommentText text)
        => text.Value;

    public static implicit operator CommentText(string text)
        => new(text);
}