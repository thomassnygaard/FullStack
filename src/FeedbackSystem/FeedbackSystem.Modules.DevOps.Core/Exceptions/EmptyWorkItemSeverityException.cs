using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.DevOps.Core.Exceptions;

public class EmptyWorkItemSeverityException : CustomException
{
    public EmptyWorkItemSeverityException() : base("Work item severity is null", "")
    {
    }
}