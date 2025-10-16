using FeedbackSystem.Modules.Rating.Core.DAL.Repositories;
using FeedbackSystem.Modules.Rating.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Rating.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Rating.Core.Commands.Handlers;

public class CreateStarItemHandler : ICommandHandler<CreateStarItem>
{
    private readonly IStarRepository _repository;
    private readonly IUserContext _userContext;

    public CreateStarItemHandler(IStarRepository repository, IUserContext userContext)
    {
        _repository = repository;
        _userContext = userContext;
    }

    public async Task HandleAsync(CreateStarItem command)
    {
        var user = _userContext.GetCurrentUser();

        if (user is null)
        {
            throw new InvalidUserException();
        }
        
        var userId = Guid.Parse(user.Name);

        
        var star = await _repository.GetAsync(command.ReferenceId);
        star.AddStarItem(new StarItem(userId, command.Value));
        await _repository.UpdateAsync(star);
    }
}