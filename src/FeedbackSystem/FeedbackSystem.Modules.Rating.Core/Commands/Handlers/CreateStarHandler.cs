using FeedbackSystem.Modules.Rating.Core.DAL.Repositories;
using FeedbackSystem.Modules.Rating.Core.Domain.Factories;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Rating.Core.Commands.Handlers;

public class CreateStarHandler : ICommandHandler<CreateStar>
{
    private readonly IStarRepository _repository;
    private readonly IRatingFactory _factory;

    public CreateStarHandler(IStarRepository repository, IRatingFactory factory)
    {
        _repository = repository;
        _factory = factory;
    }

    public async Task HandleAsync(CreateStar command)
    {
        var star = _factory.CreateStarEntity(command.ReferenceId);
        await _repository.AddAsync(star);
    }
}