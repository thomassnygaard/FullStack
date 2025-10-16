using FeedbackSystem.Modules.Rating.Core.DAL.Repositories;
using FeedbackSystem.Modules.Rating.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Rating.Core.Commands.Handlers;

public class DeleteRatingHandler : ICommandHandler<DeleteRating>
{
    private readonly IRatingRepository _repository;

    public DeleteRatingHandler(IRatingRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(DeleteRating command)
    {
        var rating = await _repository.GetAsync(command.Id);

        if (rating is null)
        {
            throw new RatingNotFoundException(command.Id);
        }

        await _repository.DeleteAsync(rating);
    }
}