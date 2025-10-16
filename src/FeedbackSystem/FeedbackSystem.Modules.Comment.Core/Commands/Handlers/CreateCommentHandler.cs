using FeedbackSystem.Modules.Comment.Core.DAL.Repositories;
using FeedbackSystem.Modules.Comment.Core.Domain.Factories;
using FeedbackSystem.Modules.Comment.Core.Exceptions;
using FeedbackSystem.Modules.Comment.Core.Messages;
using FeedbackSystem.Modules.Comment.Core.Services;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Comment.Core.Commands.Handlers;

public class CreateCommentHandler : ICommandHandler<CreateComment>
{
    private readonly ICommentRepository _commentRepository;
    private readonly ICommentFactory _commentFactory;
    private readonly IUserContext _userContext;
    private readonly IMessagePublisher _messagePublisher;


    public CreateCommentHandler(ICommentRepository commentRepository, ICommentFactory commentFactory,  IUserContext userContext, IMessagePublisher messagePublisher)
    {
        _commentRepository = commentRepository;
        _commentFactory = commentFactory;
        _userContext = userContext;
        _messagePublisher = messagePublisher;
    }

    public async Task HandleAsync(CreateComment command)
    {
        var (refId,refUserId, text) = command;

        
        
        var user = _userContext.GetCurrentUser();

        if (user is not null)
        {
            if (!string.IsNullOrWhiteSpace(user.Name))
            {
                var userId = Guid.Parse(user.Name);

                var id = Guid.NewGuid();

                var comment = _commentFactory.Create(id, userId, refId, text);

                await _commentRepository.AddAsync(comment);
                var createdMessage = new CommentCreated(userId, refId, refUserId, text);
                await _messagePublisher.Publish("Comments", "Created", createdMessage);

            }
            else
            {
                throw new InvalidUserIdException();
            }
        }
        else
        {
            throw new InvalidUserException();
        }
    }
}