using FeedbackSystem.Modules.Feedback.Core.Commands;
using FeedbackSystem.Modules.Feedback.Core.Messages;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Microsoft.Extensions.Hosting;

namespace FeedbackSystem.Modules.Feedback.Core.Services;

public class MessagingBackgroundService : BackgroundService
{
    private readonly IMessageSubscriber _messageSubscriber;
    private readonly ICommandDispatcher _commandDispatcher;

    public MessagingBackgroundService(IMessageSubscriber messageSubscriber, ICommandDispatcher commandDispatcher)
    {
        _messageSubscriber = messageSubscriber;
        _commandDispatcher = commandDispatcher;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _messageSubscriber
            .Subscribe<TotalLikesMessage>("total-likes-queue", "TotalLikes", "Rating",
                async (msg, args) =>
                {
                    var command = new UpdateTotalLikes(msg.ReferenceId, msg.TotalLikes);
                    await _commandDispatcher.DispatchAsync(command);
                })
            .Subscribe<FeedbackPublishedSuccess>("devops-feedback-publish-queue", "Publish", "DevOps",
            async (msg, args) =>
            {
                var command = new PublishFeedback(msg.Id);
                await _commandDispatcher.DispatchAsync(command);
            });
    }
}