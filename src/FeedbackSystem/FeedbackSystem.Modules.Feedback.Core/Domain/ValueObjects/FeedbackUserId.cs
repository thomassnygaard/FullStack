using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

public record FeedbackUserId
{
    public Guid Value { get; }
    
    public FeedbackUserId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new EmptyFeedbackUserIdException();
        }
        Value = value;
    }
    
    public static implicit operator Guid(FeedbackUserId id)
        => id.Value;

    public static implicit operator FeedbackUserId(Guid id)
        => new(id);
}