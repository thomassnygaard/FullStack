using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Domain.Factories;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Messages;
using FeedbackSystem.Modules.Feedback.Core.Services;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Feedback.Core.Commands.Handlers;

public class CreateFeedbackHandler : ICommandHandler<CreateFeedback>
{
    private readonly IFeedbackRepository _repository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IFeedbackFactory _factory;
    private readonly IUserContext _userContext;
    private readonly IMessagePublisher _messagePublisher;


    public CreateFeedbackHandler(IFeedbackRepository repository, IFeedbackFactory factory, IUserContext userContext, IMessagePublisher messagePublisher, ICategoryRepository categoryRepository)
    {
        _repository = repository;
        _factory = factory;
        _userContext = userContext;
        _messagePublisher = messagePublisher;
        _categoryRepository = categoryRepository;
    }

    public async Task HandleAsync(CreateFeedback command)
    {
        var ( id,  title, text,type, categoryId) = command;

        var category = await _categoryRepository.GetAsync(categoryId.GetValueOrDefault());

        var user = _userContext.GetCurrentUser();

        if (user is null)
        {
            throw new InvalidUserException();
        }

        if (!user.IsAuthenticated)
        {
            throw new InvalidUserException();
        }

        var userId = Guid.Parse(user.Name);

        if (id == Guid.Empty)
        {
            throw new InvalidIdException();
        }

        var feedbackType = new FeedbackType(type);
        if (category is null)
        {
            category = CategoryType.CreateEmptyObject();
        }
        var feedback = _factory.Create(id, userId, title, text, feedbackType, category);

        if (feedback is null)
        {
            throw new FeedbackNotFoundException(id);
        }
        
        feedback.AddUpdateItem(new FeedbackUpdateItem(userId,"Tilbakemeldingen ble opprettet.", ""));
        await _repository.AddAsync(feedback);
        var message = new FeedbackCreated(feedback.Id, feedback.UserId);
        await _messagePublisher.Publish("Feedbacks", "Created", message);
        var analyticsMessage = new FeedbackCreatedAnalytics(feedback.Id, feedbackType.ToString(), feedback.CreatedAt);
        await _messagePublisher.Publish("FeedbackAnalytics", "Created", analyticsMessage);

    }
}