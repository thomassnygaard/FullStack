using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

public record FeedbackText
{
    public string Value { get; }
    public FeedbackText(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new EmptyFeedbackTextException();
        }

        Value = value;
    }

    public static implicit operator string(FeedbackText text)
        => text.Value;

    public static implicit operator FeedbackText(string text)
        => new(text);
}