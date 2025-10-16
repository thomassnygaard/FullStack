using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Messages;
using FeedbackSystem.Modules.Feedback.Core.Services;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;

public class CreateCategoryHandler : ICommandHandler<CreateCategory>
{
    private readonly ICategoryRepository _repository;
    private readonly IUserContext _userContext;
    private readonly IFeedbackReadService _readService;

    public CreateCategoryHandler(ICategoryRepository repository, IUserContext userContext, IFeedbackReadService readService)
    {
        _repository = repository;
        _userContext = userContext;
        _readService = readService;
    }

    public async Task HandleAsync(CreateCategory command)
    {
        var (id, value) = command;


        var exists = await _readService.CategoryExistsAsync(value);

        if (exists)
        {
            throw new CategoryNameExistsException();
        }

        var user = _userContext.GetCurrentUser();
        
        if (user is null)
        {
            throw new InvalidUserException();
        }
        var roles = user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value);

        if (roles.First().ToLower() == "admin")
        {
            await _repository.AddAsync(new CategoryType(id, value));
        }
        else
        {
            throw new UnauthorizedAccessException();
        }
    }
}