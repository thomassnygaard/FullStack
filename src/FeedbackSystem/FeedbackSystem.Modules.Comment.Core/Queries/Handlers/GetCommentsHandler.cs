    using FeedbackSystem.Modules.Comment.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Comment.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Comment.Core.Domain.Entities;
using FeedbackSystem.Modules.Comment.Core.DTO;
using FeedbackSystem.Modules.Comment.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
    using FeedbackSystem.Shared.Abstractions.Pagination;
    using FeedbackSystem.Shared.Infrastructure.CQRS.Queries;
    using FeedbackSystem.Shared.Infrastructure.Pagination;
    using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Comment.Core.Queries.Handlers;

public class GetCommentsHandler : IQueryHandler<GetComments, Paged<CommentDto>>
{
    private readonly DbSet<CommentReadModel> _comments;


    public GetCommentsHandler(CommentReadDbContext context)
    {
        _comments = context.Comments;
    }

    public Task<Paged<CommentDto>> HandleAsync(GetComments query)
    {
        var comments = _comments.AsQueryable();

        if (query.ReferenceId != Guid.Empty)
        {
            comments = comments.Where(c => c.ReferenceId == query.ReferenceId);

            return comments.AsNoTracking()
                .OrderByDescending(x => x.AtCreated)
                .Select(x => x.AsDto())
                .PaginateQueryAsync(query);
        }
        throw new InvalidCommentReferenceIdException();
        
    }
}