using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;

public class UpdateTotalLikesHandler : ICommandHandler<UpdateTotalLikes>
{
    
    private readonly IFeedbackRepository _repository;

    public UpdateTotalLikesHandler(IFeedbackRepository repository)
    {
        _repository = repository;
    }
    public async Task HandleAsync(UpdateTotalLikes command)
    {
        var (id, totalLikes) = command;
        
        var feedback = await _repository.GetAsync(id);

        if (feedback is null)
        {
            throw new FeedbackNotFoundException(id);
        }
        
        feedback.UpdateTotalLikes(totalLikes);
        await _repository.UpdateAsync(feedback);
    }
}