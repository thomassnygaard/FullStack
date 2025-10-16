using FeedbackSystem.Modules.Comment.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Comment.Core.Domain.Entities;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Comment.Core.Commands.Handlers;

public class DeleteManyCommentsHandler : ICommandHandler<DeleteManyComments>
{
    private readonly CommentWriteDbContext _context;
    private readonly DbSet<CommentEntity> _comments;

    public DeleteManyCommentsHandler(CommentWriteDbContext context)
    {
        _context = context;
        _comments = context.Comments;
    }

    public async Task HandleAsync(DeleteManyComments command)
    {
        var comments = _comments.Where(x => x.ReferenceId == command.ReferenceId);

        foreach (var comment in comments)
        {
            _comments.Remove(comment);
        }

        await _context.SaveChangesAsync();
    }
}