using FeedbackSystem.Modules.Image.Core.Messages;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FeedbackSystem.Modules.Image.Core.Services;

public class MessagingBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IMessageSubscriber _messageSubscriber;

    public MessagingBackgroundService(IMessageSubscriber messageSubscriber, IServiceScopeFactory scopeFactory)
    {
        _messageSubscriber = messageSubscriber;
        _scopeFactory = scopeFactory;
    }

    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _messageSubscriber
            .Subscribe<FeedbackDeleted>("image-feedback-deleted-queue", "Deleted", "Feedbacks",
                async (msg, args) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var storageService= scope.ServiceProvider.GetRequiredService<IAzureBlobStorageService>();

                    
                    await storageService.DeleteAsync(msg.FeedbackId);
                });
        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

    }
    
}