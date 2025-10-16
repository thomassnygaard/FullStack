using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Domain.Factories;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Messages;
using FeedbackSystem.Modules.Feedback.Core.Services;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;

public class UpdateFeedbackStatusHandler : ICommandHandler<UpdateFeedbackStatus>
{
    private readonly IFeedbackRepository _repository;
    private readonly IUserContext _userContext;
    private readonly IMessagePublisher _messagePublisher;


    public UpdateFeedbackStatusHandler(IFeedbackRepository repository, IUserContext userContext, IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _userContext = userContext;
        _messagePublisher = messagePublisher;
    }

    public async Task HandleAsync(UpdateFeedbackStatus command)
    {
        var (id, status) = command;
        
        var user = _userContext.GetCurrentUser();

        if (user is null)
        {
            throw new InvalidUserException();
        }
        
        var userId = Guid.Parse(user.Name);

        var feedback = await _repository.GetAsync(id);

        if (feedback is null)
        {
            throw new FeedbackNotFoundException(command.Id);
        }

        var roles = user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value);

        
        feedback.UpdateStatus(userId, roles.First(), status);

        await _repository.UpdateAsync(feedback);

        var updateMessage = new FeedbackStatusUpdated(feedback.Id, userId, feedback.UserId, status);
        await _messagePublisher.Publish("Feedbacks", "StatusUpdated", updateMessage);
        if (StatusType.Convert(status) == StatusType.StatusTypeEnum.Completed)
        {
            var analyticsMessage = new FeedbackCompletedAnalytics(feedback.Id, DateTime.UtcNow);
            await _messagePublisher.Publish("FeedbackAnalytics", "Completed", analyticsMessage);
        }
    }
    
}