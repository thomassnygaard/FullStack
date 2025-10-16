using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.Queries.Handlers;

public class GetFeedbackTitleHandler : IQueryHandler<GetFeedbackTitle, string>
{
    private readonly DbSet<FeedbackReadModel> _feedbackReads;

    public GetFeedbackTitleHandler(FeedbackReadDbContext context)
    {
        _feedbackReads = context.Feedbacks;
    }

    public async Task<string> HandleAsync(GetFeedbackTitle query)
    {
        var feedback = await _feedbackReads.SingleOrDefaultAsync(f => f.Id == query.id);

        if (feedback is null)
        {
            throw new FeedbackNotFoundException(query.id);
        }

        var dto = feedback.AsDto();
        
        return dto.Title;
    }
}