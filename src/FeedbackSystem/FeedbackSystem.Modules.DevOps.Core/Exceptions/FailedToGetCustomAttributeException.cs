using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.DevOps.Core.Exceptions;

public class FailedToGetCustomAttributeException : CustomException
{
    public FailedToGetCustomAttributeException() : base("Failed to get a custom attribute", "")
    {
    }
}