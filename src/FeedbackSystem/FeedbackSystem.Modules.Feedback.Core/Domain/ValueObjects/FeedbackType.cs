using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;
using Humanizer;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

public class FeedbackType
{
    public FeedbackTypes Value;

    public FeedbackType(string type)
    {
        Set(type);
    }

    private void Set(string type)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            throw new EmptyFeedbackTypeException();
        }

        type = type.ToLower();

        Value = type switch
        {
            "general" => FeedbackTypes.General,
            "functionality" => FeedbackTypes.Functionality,
            "issue" => FeedbackTypes.Issue,
            _ => throw new InvalidFeedbackTypeException()
        };
    }
    public enum FeedbackTypes
    {
        General,
        Functionality,
        Issue
    }
    
    public override string ToString() 
        => $"{Value.Humanize()}";
    
}