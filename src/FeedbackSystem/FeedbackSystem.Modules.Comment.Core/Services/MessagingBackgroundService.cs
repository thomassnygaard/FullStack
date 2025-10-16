using FeedbackSystem.Modules.Comment.Core.Commands;
using FeedbackSystem.Modules.Comment.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Messages;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FeedbackSystem.Modules.Comment.Core.Services;

public class MessagingBackgroundService : BackgroundService
{
    private readonly IMessageSubscriber _messageSubscriber;
    private readonly ICommandDispatcher _commandDispatcher;
    
    public MessagingBackgroundService(IMessageSubscriber messageSubscriber, ICommandDispatcher commandDispatcher)
    {
        _messageSubscriber = messageSubscriber;
        _commandDispatcher = commandDispatcher;
    }

    protected  override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _messageSubscriber
            .Subscribe<FeedbackDeleted>("commment-feedback-deleted-queue", "Deleted", "Feedbacks",
                async (msg, args) =>
                {
                    var command = new DeleteManyComments(msg.FeedbackId);
                    await _commandDispatcher.DispatchAsync(command);
                });
        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

    }
}