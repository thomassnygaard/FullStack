using FeedbackSystem.Modules.Notification.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Notification.Core.DAL.Repositories;
using FeedbackSystem.Modules.Notification.Core.Domain.Entities;
using FeedbackSystem.Modules.Notification.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Notification.Core.DTO;
using FeedbackSystem.Modules.Notification.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Pagination;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.CQRS.Queries;
using FeedbackSystem.Shared.Infrastructure.Jwt;
using FeedbackSystem.Shared.Infrastructure.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Notification.Core.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;
    private readonly NotificationDbContext _context;
    private readonly IUserContext _userContext;

    public NotificationService(INotificationRepository repository, NotificationDbContext context, IUserContext userContext)
    {
        _repository = repository;
        _context = context;
        _userContext = userContext;
    }

    public Task<Paged<NotificationDto>> GetNotifications( int page, int count)
    {
        var notifications = _context.Notifications.AsQueryable();

        
        var user = _userContext.GetCurrentUser();

        if (user is null)
        {
            throw new EmptyUserIdException();
        }
        
        var userId = Guid.Parse(user.Name);
        
        if (userId != Guid.Empty)
        {
            notifications = notifications.Where(u => u.NotifiedId == userId);
            
            // This is to prevent current users from getting notifications on their own actions.
            notifications = notifications.Where(u => u.NotifierId != userId);

            return   notifications.AsNoTracking()
                .OrderByDescending(x => x.NotifiedAt)
                .Select(u => u.AsDto())
                .PaginateQuery(page, count);


        }

        throw new EmptyUserIdException();
        
    }

    public async Task CreateNotification(Guid notifiedId, Guid referenceId, Guid notifierId, string type, string value)
    {
        var id = Guid.NewGuid();
        var entity = new NotificationEntity(id, referenceId, notifierId, notifiedId, new NotificationType(type), value);
        await _repository.AddAsync(entity);
    }

    public async Task DeleteNotifications(Guid referenceId)
    {
        var notifications = _context.Notifications.Where(x => x.ReferenceId == referenceId);
        await _repository.DeleteManyAsync(notifications);

    }
}