using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Services;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;

public class CreateFeedbackUpdateHandler : ICommandHandler<CreateFeedbackUpdate>
{
    private readonly IFeedbackRepository _repository;
    private readonly IUserContext _userContext;


    public CreateFeedbackUpdateHandler(IFeedbackRepository repository, IUserContext userContext)
    {
        _repository = repository;
        _userContext = userContext;
    }

    public async Task HandleAsync(CreateFeedbackUpdate command)
    {
        var (referenceId, title, text) = command;

        var user = _userContext.GetCurrentUser();

        if (user is null)
        {
            throw new InvalidUserException();
        }
        
        var userId = Guid.Parse(user.Name);
        
        var feedback = await _repository.GetAsync(referenceId);

        if (feedback is null)
        {
            throw new FeedbackNotFoundException(referenceId);
        }

        var roles = user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value);

        if (roles.First().ToLower() == "admin")
        {
            feedback.AddUpdateItem(new FeedbackUpdateItem( userId,title, text));
        
            await _repository.UpdateAsync(feedback);
        }
        else
        {
            throw new UnauthorizedAccessException();
        }

    }
}