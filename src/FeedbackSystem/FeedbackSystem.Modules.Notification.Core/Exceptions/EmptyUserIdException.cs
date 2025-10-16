using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Notification.Core.Exceptions;

public class EmptyUserIdException : CustomException
{
    public EmptyUserIdException() : base("The received userid is empty", "den innsendte brukeriden er tom")
    {
        
    }
}