using FeedbackSystem.Modules.Comment.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Comment.Core.Domain.Entities;
using FeedbackSystem.Modules.Comment.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Comment.Core.DAL.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly CommentWriteDbContext _context;
        private readonly DbSet<CommentEntity> _comments;

        public CommentRepository(CommentWriteDbContext context)
        {
            _context = context;
            _comments = context.Comments;
        } 
        public async Task AddAsync(CommentEntity comment)
        {
            await _comments.AddAsync(comment);
            await _context.SaveChangesAsync();
        }

        public async Task<CommentEntity> GetAsync(Guid id)
            => await _comments.SingleOrDefaultAsync(f => f.Id == id) ?? throw new InvalidCommentIdException();
        
        public async Task<bool> DeleteAsync(CommentEntity comment)
        {
            var removed = _comments.Remove(comment);
            await _context.SaveChangesAsync();
            return removed.IsKeySet;
        }

        public async Task UpdateAsync(CommentEntity comment)
        {
            _comments.Update(comment);
            await _context.SaveChangesAsync();
        }
    }
}