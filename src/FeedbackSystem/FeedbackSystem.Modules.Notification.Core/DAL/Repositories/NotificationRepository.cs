using FeedbackSystem.Modules.Notification.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Notification.Core.Domain.Entities;
using FeedbackSystem.Modules.Notification.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Notification.Core.DAL.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly NotificationDbContext _context;
    private readonly DbSet<NotificationEntity> _notifications;

    public NotificationRepository(NotificationDbContext context)
    {
        _context = context;
        _notifications = context.Notifications;
    }

    public async Task<NotificationEntity> GetAsync(Guid id)
    {
        var entity = await _notifications.SingleOrDefaultAsync(x => x.Id == id);

        if (entity == null)
        {
            throw new NotificationNotFoundException(id);
        }

        return entity;
    }

    public async Task AddAsync(NotificationEntity notificationEntity)
    {
        await _notifications.AddAsync(notificationEntity);
        await _context.SaveChangesAsync();
    }
    
    public async Task UpdateAsync(NotificationEntity notificationEntity)
    {
        _notifications.Update(notificationEntity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(NotificationEntity notificationEntity)
    {
        _notifications.Remove(notificationEntity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteManyAsync(IEnumerable<NotificationEntity> notificationEntities)
    {

        foreach (var notification in notificationEntities)
        {
            _context.Remove(notification);
        }
        await _context.SaveChangesAsync();
    }
}