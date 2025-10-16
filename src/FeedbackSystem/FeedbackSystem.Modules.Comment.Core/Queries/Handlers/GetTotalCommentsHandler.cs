using FeedbackSystem.Modules.Comment.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Comment.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Comment.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Comment.Core.Queries.Handlers;

public class GetTotalCommentsHandler :IQueryHandler<GetTotalComments, int>
{
    private readonly DbSet<CommentReadModel> _comments;


    public GetTotalCommentsHandler(CommentReadDbContext context)
    {
        _comments = context.Comments;
    }
    public async Task<int> HandleAsync(GetTotalComments query)
    {
        var comments = _comments.AsQueryable();

        if (query.ReferenceId != Guid.Empty)
        {
            comments = comments.Where(c => c.ReferenceId == query.ReferenceId);
            return await comments.CountAsync();
        }
        throw new InvalidCommentReferenceIdException();
    }
}