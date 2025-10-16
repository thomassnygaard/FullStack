using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;

public class DeleteCategoryHandler : ICommandHandler<DeleteCategory>
{
    private readonly ICategoryRepository _repository;

    public DeleteCategoryHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(DeleteCategory command)
    {
        var category = await _repository.GetAsync(command.Id);

        if (category is null)
        {
            throw new InvalidCategoryTypeIdException(command.Id);
        }

        await _repository.DeleteAsync(category);
    }
}