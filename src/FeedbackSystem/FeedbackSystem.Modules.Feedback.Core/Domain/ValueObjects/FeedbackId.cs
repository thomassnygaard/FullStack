using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

public record FeedbackId
{
    public Guid Value { get; }

    public FeedbackId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new EmptyFeedbackIdException();
        }
        Value = value;
    }
    
    public static implicit operator Guid(FeedbackId id)
        => id.Value;

    public static implicit operator FeedbackId(Guid id)
        => new(id);
}