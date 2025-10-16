using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Messages;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;

public class DeleteFeedbackHandler : ICommandHandler<DeleteFeedback>
{
    private readonly IFeedbackRepository _repository;
    private readonly IMessagePublisher _publisher;
    private readonly IUserContext _userContext;
    public DeleteFeedbackHandler(IFeedbackRepository repository, IMessagePublisher publisher, IUserContext userContext)
    {
        _repository = repository;
        _publisher = publisher;
        _userContext = userContext;
    }

    public async Task HandleAsync(DeleteFeedback command)
    {
        var feedback = await _repository.GetAsync(command.Id);

        var user = _userContext.GetCurrentUser();

        if (user is null)
        {
            throw new InvalidUserException();
        }

        if (user.Name != null)
        {
            var userId = Guid.Parse(user.Name);

            if (feedback is null)
            {
                throw new FeedbackNotFoundException(command.Id);
            }
        
            var roles = user.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value);

            if (userId.Equals(feedback.UserId) || roles.First() == "admin")
            {
                await _repository.DeleteAsync(feedback);
                await _publisher.Publish("Feedbacks","Deleted", new FeedbackDeleted(command.Id));
            }
        }
        
    }
}