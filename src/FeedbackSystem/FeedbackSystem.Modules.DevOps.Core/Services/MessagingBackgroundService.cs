
using FeedbackSystem.Modules.DevOps.Core.Messages.Publish;
using FeedbackSystem.Modules.DevOps.Core.Messages.Subscribe;
using FeedbackSystem.Shared.Abstractions.DevOps;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FeedbackSystem.Modules.DevOps.Core.Services;

public class MessagingBackgroundService : BackgroundService
{
    private readonly IMessageSubscriber _messageSubscriber;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IMessagePublisher _messagePublisher;
    public MessagingBackgroundService(IMessageSubscriber messageSubscriber, IServiceScopeFactory scopeFactory, IMessagePublisher messagePublisher)
    {
        _messageSubscriber = messageSubscriber;
        _scopeFactory = scopeFactory;
        _messagePublisher = messagePublisher;
    }

    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {

        _messageSubscriber
            .Subscribe<FeedbackPublished>("devops-feedback-publish-queue", "Publish", "Feedbacks",
                async (msg, args) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<DevOpsService>();
                    var tags = new List<string>();
                    if (msg.Category != "Empty")
                    {
                        tags.Add(msg.Category);
                    }
                    tags.Add(msg.Type);
                    tags.Add(msg.Id.ToString());
                    await service.CreateWorkItemAsync(msg.Title,msg.Text, tags);
                    
                    var publishedMessage = new FeedbackPublishedSuccess(msg.Id);
                    await _messagePublisher.Publish("DevOps", "Publish", publishedMessage);
                });
        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
    }
}