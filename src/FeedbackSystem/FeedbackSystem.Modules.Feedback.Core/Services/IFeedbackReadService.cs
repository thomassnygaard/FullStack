namespace FeedbackSystem.Modules.Feedback.Core.Services
{

    public interface IFeedbackReadService
    {
        Task<bool> CategoryExistsAsync(string title);
        Task<bool> ExistsByTitleAsync(string title);
        Task<bool> ExistsByIdAsync(Guid id);
    }
}