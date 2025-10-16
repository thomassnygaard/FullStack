using FeedbackSystem.Modules.Comment.Core.Domain.Entities;

namespace FeedbackSystem.Modules.Comment.Core.DAL.Repositories
{
    public interface ICommentRepository
    {
        Task AddAsync(CommentEntity comment);
        Task<CommentEntity> GetAsync(Guid id);
        Task<bool> DeleteAsync(CommentEntity comment);
        Task UpdateAsync(CommentEntity comment);
    }
}