using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.Queries.Handlers;

public class GetFeedbackHandler : IQueryHandler<GetFeedback, FeedbackDto>
{
    private readonly DbSet<FeedbackReadModel> _feedbackReads;

    public GetFeedbackHandler(FeedbackReadDbContext context)
    {
        _feedbackReads = context.Feedbacks;
    }

    public async Task<FeedbackDto> HandleAsync(GetFeedback query)
    {
        var feedback = await _feedbackReads.SingleOrDefaultAsync(f => f.Id == query.id);

        if (feedback is null)
        {
            throw new FeedbackNotFoundException(query.id);
        }
        
        return feedback.AsDto();
    }
}