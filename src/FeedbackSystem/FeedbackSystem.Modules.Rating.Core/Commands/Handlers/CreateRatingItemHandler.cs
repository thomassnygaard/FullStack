using FeedbackSystem.Modules.Rating.Core.DAL.Repositories;
using FeedbackSystem.Modules.Rating.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Rating.Core.Exceptions;
using FeedbackSystem.Modules.Rating.Core.Messages;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Rating.Core.Commands.Handlers;

public class CreateRatingItemHandler : ICommandHandler<CreateRatingItem>
{
    private readonly IRatingRepository _repository;
    private readonly IUserContext _userContext;
    private readonly IMessagePublisher _messagePublisher;

    public CreateRatingItemHandler(IRatingRepository repository, IUserContext userContext, IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _userContext = userContext;
        _messagePublisher = messagePublisher;
    }

    public async Task HandleAsync(CreateRatingItem command)
    {
        var user = _userContext.GetCurrentUser();

        if (user is null)
        {
            throw new InvalidUserException();
        }
        
        var userId = Guid.Parse(user.Name);

        var rating = await _repository.GetAsync(command.ReferenceId);
        rating.AddRatingItem(new RatingItem(userId));
        await _repository.UpdateAsync(rating);
        
        var ratingMessage = new TotalLikesMessage(rating.ReferenceId, rating.TotalLikes());
        await _messagePublisher.Publish("Rating", "TotalLikes", ratingMessage);
    }
}