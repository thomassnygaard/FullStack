using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

public record FeedbackSubscriber
{
    public Guid Id { get; set; }
    public Guid Value { get; }
    
    public FeedbackSubscriber(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new EmptyFeedbackSubscriberIdException();
        }
        Value = value;
    }
    
    public static implicit operator Guid(FeedbackSubscriber id)
        => id.Value;

    public static implicit operator FeedbackSubscriber(Guid id)
        => new(id);
}