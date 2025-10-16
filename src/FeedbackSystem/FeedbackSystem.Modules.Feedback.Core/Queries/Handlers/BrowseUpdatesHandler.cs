using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Pagination;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.CQRS.Queries;
using FeedbackSystem.Shared.Infrastructure.Jwt;
using FeedbackSystem.Shared.Infrastructure.Pagination;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FeedbackSystem.Modules.Feedback.Core.Queries.Handlers;

public class BrowseUpdatesHandler : IQueryHandler<BrowseUpdates, Paged<UpdateDto>>
{
    private readonly DbSet<FeedbackReadModel> _feedbacks;
    private readonly FeedbackReadDbContext _context;
    private readonly IUserContext _userContext;

    public BrowseUpdatesHandler(FeedbackReadDbContext context, IUserContext userContext)
    {
        _feedbacks = context.Feedbacks;
        _context = context;
        _userContext = userContext;
    }

    public Task<Paged<UpdateDto>> HandleAsync(BrowseUpdates query)
    {
        var feedbacks = _feedbacks.Include(f => f.UpdateItems).AsQueryable();
        var feedback = feedbacks.FirstOrDefault(x => x.Id == query.Id);
        if (feedback != null)
        {
            var updates = feedback.UpdateItems.AsQueryable();
            return updates
                .OrderByDescending(x => x.AtCreated)
                .Select(x => x.AsDto())
                .PaginateQuery(query.Page,query.Count);
        }

        throw new FeedbackNotFoundException(query.Id);
    }
}