using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Notification.Core.Exceptions;

public class NotificationNotFoundException : CustomException
{
    public NotificationNotFoundException(Guid id) : base($"Notification with ID: {id} could not be found. ", "Kunne ikke finne notifikasjon.")
    {
    }
}