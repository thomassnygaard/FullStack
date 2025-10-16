using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Pagination;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.CQRS.Queries;
using FeedbackSystem.Shared.Infrastructure.Jwt;
using FeedbackSystem.Shared.Infrastructure.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.Queries.Handlers;

public class BrowseFeedbacksHandler : IQueryHandler<BrowseFeedbacks, Paged<FeedbackDto>>
{
    private readonly DbSet<FeedbackReadModel> _feedbacks;
    private readonly IUserContext _userContext;

    public BrowseFeedbacksHandler(FeedbackReadDbContext context, IUserContext userContext)
    {
        _feedbacks = context.Feedbacks;
        _userContext = userContext;
    }

    public Task<Paged<FeedbackDto>> HandleAsync(BrowseFeedbacks query)
    {
        var feedbacks = _feedbacks.AsQueryable();

        if (query.CategoryId.HasValue)
        {
            feedbacks = _feedbacks.Where(x => x.Category.Contains($"{query.CategoryId}"));
        }
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            feedbacks = feedbacks.Where(x => x.Status.ToLower().Contains(query.Status.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(query.Type))
        {
            feedbacks = feedbacks.Where(x => string.Equals(x.Type.ToLower(), query.Type.ToLower()));
        }

        if (query.UserId.HasValue)
        {
            feedbacks = feedbacks.Where(x => x.UserId == query.UserId);
        }

        if (query.showPrivate)
        {
            var user = _userContext.GetCurrentUser();
           
            
            if (user.Name != null)
            {
                var userId = Guid.Parse(user.Name);
                feedbacks = feedbacks.Where(x => x.UserId == userId);
            }
            else
            {
                throw new InvalidUserException();
            }
        }

        if (!string.IsNullOrWhiteSpace(query.SortBy))
        {
            if (query.SortBy.Equals("time-dec"))
            {
                feedbacks = feedbacks.OrderByDescending(x => x.PingedAt);
            }

            else if (query.SortBy.Equals("time-asc"))
            {
                feedbacks = feedbacks.OrderBy(x => x.PingedAt);
            }

            else if (query.SortBy.Equals("like"))
            {
                feedbacks = feedbacks.OrderByDescending(x => x.TotalLikes);
            }
            else
            {
                feedbacks = feedbacks.OrderByDescending(x => x.PingedAt);
            }
        }
        else
        {
            feedbacks = feedbacks.OrderByDescending(x => x.PingedAt);
        }


        return feedbacks.AsNoTracking()
            .Select(x => x.AsDto())
            .PaginateQueryAsync(query);
    }

  
}