using FeedbackSystem.Modules.Notification.Core.DTO;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Pagination;

namespace FeedbackSystem.Modules.Notification.Core.Services;

public interface INotificationService
{
    Task<Paged<NotificationDto>> GetNotifications(int page, int count);
    Task CreateNotification(Guid userId, Guid referenceId, Guid notifierId, string type, string value);
    Task DeleteNotifications(Guid referenceId);
}