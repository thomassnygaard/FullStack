using FeedbackSystem.Modules.Feedback.Core.Domain.Entities;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.DTO;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.Repositories
{
    public interface IFeedbackRepository
    {
        Task<FeedbackEntity> GetAsync(FeedbackId id);
        Task AddAsync(FeedbackEntity feedbackEntity);
        Task UpdateAsync(FeedbackEntity feedbackEntity);
        Task DeleteAsync(FeedbackEntity feedbackEntity);
    }
}