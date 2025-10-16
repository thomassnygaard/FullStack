using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Domain.Factories;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Services;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;

public class PingFeedbackHandler : ICommandHandler<PingFeedback>
{
    private readonly IFeedbackRepository _repository;


    public PingFeedbackHandler(IFeedbackRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(PingFeedback command)
    {

        var feedback = await _repository.GetAsync(command.Id);

        if (feedback is null)
        {
            throw new FeedbackNotFoundException(command.Id);
        }
        
        feedback.Ping();
        
        // feedback.UpdateStatus(userId, role, status);
        await _repository.UpdateAsync(feedback);
    }
}