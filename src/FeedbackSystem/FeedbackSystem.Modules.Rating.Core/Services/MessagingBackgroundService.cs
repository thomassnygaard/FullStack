using FeedbackSystem.Modules.Rating.Core.Commands;
using FeedbackSystem.Modules.Rating.Core.Messages;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Microsoft.Extensions.Hosting;

namespace FeedbackSystem.Modules.Rating.Core.Services;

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
            .Subscribe<FeedbackCreated>("feedback-created-queue", "Created", "Feedbacks",
                async (msg, args) =>
                {
                    var rating = new CreateRating(msg.FeedbackId);
                    var star = new CreateStar(msg.FeedbackId);
                    await _commandDispatcher.DispatchAsync(rating);
                    await _commandDispatcher.DispatchAsync(star);
                })
            .Subscribe<FeedbackDeleted>("feedback-deleted-queue", "Deleted", "Feedbacks",
            async (msg, args) =>
            {
                var deleteRating = new DeleteRating(msg.FeedbackId);
                var deleteStar = new DeleteStar(msg.FeedbackId);
                await _commandDispatcher.DispatchAsync(deleteRating);
                await _commandDispatcher.DispatchAsync(deleteStar);
            });
        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

    }
}