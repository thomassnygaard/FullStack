using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

public record FeedbackTitle
{
    public string Value { get; }

    public FeedbackTitle(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new EmptyFeedbackTitleException();
        }

        Value = value;
    }

    public static implicit operator string(FeedbackTitle title)
        => title.Value;

    public static implicit operator FeedbackTitle(string title)
        => new(title);
}