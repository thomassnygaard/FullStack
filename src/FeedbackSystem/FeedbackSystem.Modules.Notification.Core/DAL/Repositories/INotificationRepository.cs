using FeedbackSystem.Modules.Notification.Core.Domain.Entities;

namespace FeedbackSystem.Modules.Notification.Core.DAL.Repositories;

public interface INotificationRepository
{
    Task<NotificationEntity> GetAsync(Guid id);
    Task AddAsync(NotificationEntity notificationEntity);
    Task DeleteManyAsync(IEnumerable<NotificationEntity> notificationEntities);
}