using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Notification.Core.Domain.Exceptions;

public class InvalidNotificationTypeException : CustomException
{
    public InvalidNotificationTypeException() : base("Invalid notification type", "Ugyldig notifikasjons id.")
    {
    }
}