using FeedbackSystem.Modules.Notification.Core.DAL.Repositories;
using FeedbackSystem.Modules.Notification.Core.Domain.Entities;
using FeedbackSystem.Modules.Notification.Core.Messages;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FeedbackSystem.Modules.Notification.Core.Services;

public class MessagingBackgroundService : BackgroundService
{
    private readonly IMessageSubscriber _subscriber;
    private readonly IServiceScopeFactory _scopeFactory;

    public MessagingBackgroundService(IMessageSubscriber subscriber, IServiceScopeFactory scopeFactory)
    {
        _subscriber = subscriber;
        _scopeFactory = scopeFactory;
    }

    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _subscriber
            .Subscribe<FeedbackStatusUpdated>("notification-feedback-updated-queue", "StatusUpdated", "Feedbacks",
                async (msg, args) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<INotificationService>();

                    // Creates notifications to the feedback poster if status is changed.
                    await service.CreateNotification(msg.FeedbackUserId, msg.FeedbackId, msg.UserId, "status", msg.Status);
                })
            .Subscribe<FeedbackDeleted>("notification-feedback-deleted-queue", "Deleted", "Feedbacks",
                async (msg, args) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<INotificationService>();
                    
                    // Deletes all notifications to a feedback if it is deleted.
                    await service.DeleteNotifications(msg.FeedbackId);
                })
            .Subscribe<CommentCreated>("notification-comment-created-queue", "Created", "Comments",
                async (msg, args) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<INotificationService>();

                    // Creates notifications to the feedback poster if status is changed.
                    await service.CreateNotification(msg.ReferenceUserId, msg.ReferenceId, msg.UserId, "comment", msg.Text);
                })
            .Subscribe<CommentDeleted>("notification-comment-deleted-queue", "Deleted", "Comments",
                async (msg, args) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<INotificationService>();
                    
                    // Deletes all notifications to a feedback if it is deleted.
                    await service.DeleteNotifications(msg.Id);
                });

        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
    }
}