using FeedbackSystem.Modules.Rating.Core.DAL.Repositories;
using FeedbackSystem.Modules.Rating.Core.Domain.Factories;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Rating.Core.Commands.Handlers;

public class CreateRatingHandler : ICommandHandler<CreateRating>
{
    private readonly IRatingRepository _repository;
    private readonly IRatingFactory _factory;

    public CreateRatingHandler(IRatingRepository repository, IRatingFactory factory)
    {
        _repository = repository;
        _factory = factory;
    }

    public async Task HandleAsync(CreateRating command)
    {
        var rating = _factory.CreateRatingEntity(command.ReferenceId);
        await _repository.AddAsync(rating);
    }
}