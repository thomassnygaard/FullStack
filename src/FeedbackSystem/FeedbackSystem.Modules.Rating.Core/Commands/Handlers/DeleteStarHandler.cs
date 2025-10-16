using FeedbackSystem.Modules.Rating.Core.DAL.Repositories;
using FeedbackSystem.Modules.Rating.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Rating.Core.Commands.Handlers;

public class DeleteStarHandler : ICommandHandler<DeleteStar>
{
    private readonly IStarRepository _repository;

    public DeleteStarHandler(IStarRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(DeleteStar command)
    {
        var rating = await _repository.GetAsync(command.Id);

        if (rating is null)
        {
            throw new StarNotFoundException(command.Id);
        }

        await _repository.DeleteAsync(rating);
    }
}