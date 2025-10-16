using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;

public class PublishFeedbackHandler : ICommandHandler<PublishFeedback>
{
    private readonly IFeedbackRepository _repository;

    public PublishFeedbackHandler(IFeedbackRepository repository)
    {
        _repository = repository;
    }

    public  async Task HandleAsync(PublishFeedback command)
    {
        var feedback = await _repository.GetAsync(command.id);

        feedback.Publish();

        await _repository.UpdateAsync(feedback);
    }
}