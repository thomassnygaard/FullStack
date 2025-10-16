using System.Security.Claims;
using FeedbackSystem.Modules.Comment.Core.DAL.Repositories;
using FeedbackSystem.Modules.Comment.Core.Exceptions;
using FeedbackSystem.Modules.Comment.Core.Messages;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;

namespace FeedbackSystem.Modules.Comment.Core.Commands.Handlers;

public class DeleteCommentHandler : ICommandHandler<DeleteComment>
{
    private readonly IUserContext _userContext;
    private readonly ICommentRepository _repository;
    private readonly IMessagePublisher _messagePublisher;


    public DeleteCommentHandler(IUserContext userContext, ICommentRepository repository, IMessagePublisher messagePublisher)
    {
        _userContext = userContext;
        _repository = repository;
        _messagePublisher = messagePublisher;
    }

    public async Task HandleAsync(DeleteComment command)
    {
        var comment = await _repository.GetAsync(command.Id);

        var user = _userContext.GetCurrentUser();

        if (user is null)
        {
            throw new InvalidUserException();
        }

        if (user.Name != null)
        {
            var userId = Guid.Parse(user.Name);

            if (comment is null)
            {
                throw new CommentNotFoundException(command.Id);
            }
        
            var roles = user.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value);

            if (userId.Equals(comment.UserId) || roles.First() == "admin")
            {
                await _repository.DeleteAsync(comment);
                var deletedMessage = new CommentDeleted(command.Id);
                await _messagePublisher.Publish("Comments", "Deleted", deletedMessage);
            }
        }
    }
}