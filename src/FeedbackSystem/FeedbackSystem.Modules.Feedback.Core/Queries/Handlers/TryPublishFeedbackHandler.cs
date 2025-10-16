using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Messages;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.MessageBroker;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.Queries.Handlers;

public class TryPublishFeedbackHandler : IQueryHandler<TryPublishFeedback, bool>
{
    private readonly DbSet<FeedbackReadModel> _feedbacks;
    private readonly IUserContext _userContext;
    private readonly IMessagePublisher _messagePublisher;

    public TryPublishFeedbackHandler(FeedbackReadDbContext context, IUserContext userContext, IMessagePublisher messagePublisher)
    {
        _userContext = userContext;
        _messagePublisher = messagePublisher;
        _feedbacks = context.Feedbacks;
    }

    public async Task<bool> HandleAsync(TryPublishFeedback query)
    {
        Console.WriteLine(query.id);
        
        var user = _userContext.GetCurrentUser();

        if (user is null)
        {
            throw new InvalidUserException();
        }
        
        var userId = Guid.Parse(user.Name);
        
        var roles = user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value);

        var feedback =  await _feedbacks.SingleOrDefaultAsync(x => x.Id == query.id);

        if (feedback != null)
        {
            if (!feedback.Published)
            {
                var dto = feedback.AsDto();
                if (roles.First().ToLower() == "admin")
                {
                    var tryPublishMessage = new FeedbackPublished(dto.Id, dto.Title, dto.Text, dto.Category.Value, dto.Type, dto.Status.Value);
                    await _messagePublisher.Publish("Feedbacks", "Publish", tryPublishMessage);
                    return true;
                }
            }
        }

      
        return false;
    }
}