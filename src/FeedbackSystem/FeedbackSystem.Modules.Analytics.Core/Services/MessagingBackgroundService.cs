using FeedbackSystem.Modules.Analytics.Core.DAL.Repositories;
using FeedbackSystem.Modules.Analytics.Core.Entities;
using FeedbackSystem.Modules.Analytics.Core.Messages;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace FeedbackSystem.Modules.Analytics.Core.Services;

public class MessagingBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IMessageSubscriber _messageSubscriber;

    public MessagingBackgroundService(IMessageSubscriber messageSubscriber, IServiceScopeFactory scopeFactory)
    {
        _messageSubscriber = messageSubscriber;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _messageSubscriber
            .Subscribe<FeedbackCreatedAnalytics>("feedback-created-analytics-queue", "Created", "FeedbackAnalytics",
                async (msg, args) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<IAnalyticsRepository>();

                    
                    await repository.AddAsync(new AnalyticsEntity
                    {
                        AtCompleted = msg.AtCreated,
                        AtCreated = msg.AtCreated,
                        Completed = false,
                        Id = msg.FeedbackId,
                        Type = msg.Type
                    });
                })
            .Subscribe<FeedbackCompletedAnalytics>("feedback-completed-analytics-queue", "Completed", "FeedbackAnalytics",
                async (msg, args) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<IAnalyticsRepository>();

                    
                    var analytics = await repository.GetAsync(msg.FeedbackId);
                    analytics.Completed = true;
                    analytics.AtCompleted = msg.AtCompleted;
                    await repository.UpdateAsync(analytics);
                })
            .Subscribe<FeedbackDeleted>("feedback-deleted-analytics-queue", "Deleted", "Feedbacks",
                async (msg, args) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<IAnalyticsRepository>();

                    
                    var analytics = await repository.GetAsync(msg.FeedbackId);
                    await repository.DeleteAsync(analytics);
                });

        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
    }
}